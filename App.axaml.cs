using System.Net.Http;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using HubLink.Services;
using HubLink.ViewModels;

namespace HubLink;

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
            var settings = AppSettings.Load();
            IShipmentApiService api = new ShipmentApiService(new HttpClient(), settings);
            var vm = new MainViewModel(api, new CsvExportService());

            desktop.MainWindow = new MainWindow { DataContext = vm };

            // Load shipments on startup (async, does not block the window)
            vm.RefreshCommand.Execute(null);
        }

        base.OnFrameworkInitializationCompleted();
    }
}