using System.Configuration;
using System.Data;
using System.Windows;

namespace Openfield;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs _StartupEventArgs)
    {
        base.OnStartup(_StartupEventArgs);
        // TODO: Implementation
        // Services Initialization
        var _OpenfieldWindow = new OpenfieldWindow();
        _OpenfieldWindow.Show();
    }
}

