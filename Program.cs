using System;
using System.Threading;
using System.Windows.Forms;
using LlmChatApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        // STA 스레드 + WinForms 동기화 컨텍스트 명시적 고정
        ApplicationConfiguration.Initialize();

        // WindowsFormsSynchronizationContext를 현재 스레드에 설치
        // → async/await가 항상 UI(STA) 스레드로 복귀하도록 보장
        SynchronizationContext.SetSynchronizationContext(
            new WindowsFormsSynchronizationContext());

        Application.Run(new MainForm());
    }
}
