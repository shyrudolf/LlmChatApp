namespace LlmChatApp;

partial class MainForm
{
    private Microsoft.Web.WebView2.WinForms.WebView2 webView = null!;

    private void InitializeComponent()
    {
        webView = new Microsoft.Web.WebView2.WinForms.WebView2();
        SuspendLayout();

        webView.Dock = DockStyle.Fill;
        Controls.Add(webView);

        Text = "LLM Chat";
        Size = new System.Drawing.Size(820, 680);
        MinimumSize = new System.Drawing.Size(500, 400);
        StartPosition = FormStartPosition.CenterScreen;

        ResumeLayout(false);
    }
}
