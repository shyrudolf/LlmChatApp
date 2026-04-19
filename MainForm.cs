using Microsoft.Web.WebView2.Core;
using LlmChatApp.Services;
using System.Text.Json;

namespace LlmChatApp;

public partial class MainForm : Form
{
    private IChatService? _chatService;
    private CancellationTokenSource? _cts;

    public MainForm()
    {
        InitializeComponent();
    }

    // ── 폼 OnLoad 오버라이드 (UI 스레드 보장) ────────────────
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // async void는 WinForms 이벤트에서 유일하게 안전한 패턴
        InitializeWebViewAsync();
    }

    private async void InitializeWebViewAsync()
    {
        try
        {
            // UI 스레드에서 직접 호출 — Task.Run, ConfigureAwait(false) 절대 사용 금지
            await webView.EnsureCoreWebView2Async(null);

            webView.CoreWebView2.WebMessageReceived += OnWebMessageReceived;

            var htmlPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "wwwroot", "chat.html");
            webView.CoreWebView2.Navigate($"file:///{htmlPath.Replace('\\', '/')}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"WebView2 초기화 실패:\n{ex.Message}",
                "초기화 오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── JS에서 메시지 수신 ────────────────────────────────────
    private async void OnWebMessageReceived(
        object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        var json = e.TryGetWebMessageAsString();
        if (json is null) return;

        var msg = JsonSerializer.Deserialize<WebMessage>(json);
        if (msg is null) return;

        switch (msg.Type)
        {
            case "init":
                _chatService = new SemanticKernelChatService(msg.Payload ?? "");
                break;
            case "send":
                await StreamResponseAsync(msg.Payload ?? "");
                break;
            case "cancel":
                _cts?.Cancel();
                break;
        }
    }

    // ── LLM 스트리밍 응답 ─────────────────────────────────────
    private async Task StreamResponseAsync(string userMessage)
    {
        if (_chatService is null)
        {
            await CallJsAsync("showError", "API Key를 먼저 입력해주세요.");
            return;
        }

        _cts = new CancellationTokenSource();

        try
        {
            await CallJsAsync("startAssistantMessage");

            await foreach (var token in _chatService.SendAsync(userMessage, _cts.Token))
            {
                await CallJsAsync("appendToken", token);
            }

            await CallJsAsync("endAssistantMessage");
        }
        catch (OperationCanceledException)
        {
            await CallJsAsync("endAssistantMessage");
        }
        catch (Exception ex)
        {
            await CallJsAsync("showError", ex.Message);
        }
    }

    // ── JS 함수 호출 헬퍼 ────────────────────────────────────
    // InvokeRequired 체크 — Task.Run 제거 (MTA 진입 방지)
    private async Task CallJsAsync(string funcName, string? arg = null)
    {
        if (IsDisposed || !IsHandleCreated) return;

        if (InvokeRequired)
        {
            await Invoke(() => _ = CallJsAsync(funcName, arg));
            return;
        }

        var safeArg = arg is null
            ? "null"
            : JsonSerializer.Serialize(arg);

        await webView.ExecuteScriptAsync($"window.chatUI.{funcName}({safeArg})");
    }

    private record WebMessage(string Type, string? Payload);
}
