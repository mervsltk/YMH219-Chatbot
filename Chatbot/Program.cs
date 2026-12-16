using Chatbot.Services;

namespace Chatbot;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(new ChatServisi(), new GecmisDosyaServisi()));
    }
}
