using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using NNTP_Project.View;

namespace NNTP_Project;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Start with login screen instead of main window
            desktop.MainWindow = new LoginScreen();
            
            // Optional: Handle what happens after login
            // You can set up an event or callback to switch to MainWindow
        }

        base.OnFrameworkInitializationCompleted();
    }
}