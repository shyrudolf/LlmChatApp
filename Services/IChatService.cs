namespace LlmChatApp.Services;

public interface IChatService
{
    // 스트리밍: 토큰이 올 때마다 yield return
    IAsyncEnumerable<string> SendAsync(
        string userMessage,
        CancellationToken ct = default);
}
