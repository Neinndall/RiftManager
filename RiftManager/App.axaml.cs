using System;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using RiftManager.Parsers;
using RiftManager.Services;
using RiftManager.Utils;
using RiftManager.Views.ViewModels;
using RiftManager.Views;

namespace RiftManager
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Core singletons
            services.AddSingleton<LogService>();
            services.AddSingleton<HttpClient>();
            services.AddSingleton<DirectoriesCreator>();
            services.AddSingleton<RiotClientManifestService>();

            // Parsers & scraping services
            services.AddTransient<NavigationParser>();
            services.AddTransient<DetailPageParser>();
            services.AddTransient<CatalogParser>();
            services.AddTransient<JsonFetcherService>();
            services.AddTransient<WebScraper>();
            services.AddTransient<AssetDownloader>();
            services.AddTransient<BundleService>();
            services.AddTransient<RiotAudioLoader>();
            services.AddTransient<EmbedAssetScraperService>();
            services.AddTransient<TftEventService>();
            services.AddTransient<EventCoordinatorService>();
            services.AddTransient<EventProcessor>();

            // Presentation layer (MVVM)
            services.AddSingleton<MainWindowViewModel>();
            services.AddTransient<MainWindow>();

            return services.BuildServiceProvider();
        }

        public override void OnFrameworkInitializationCompleted()
        {
            ServiceProvider = ConfigureServices();

            var logService = ServiceProvider.GetRequiredService<LogService>();
            logService.Log("Application starting up.");

            // Global unhandled exception hooks
            AppDomain.CurrentDomain.UnhandledException += (_, args) =>
            {
                if (args.ExceptionObject is Exception ex)
                {
                    logService.LogError($"[CRITICAL UNHANDLED EXCEPTION - AppDomain] {ex.Message}\n{ex.StackTrace}");
                }
            };

            TaskScheduler.UnobservedTaskException += (_, args) =>
            {
                logService.LogError($"[UNOBSERVED TASK EXCEPTION] {args.Exception.Message}");
                args.SetObserved();
            };

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.Exit += (_, _) =>
                {
                    logService.Log("Application exiting.");
                    logService.Dispose();
                };

                var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
                desktop.MainWindow = mainWindow;
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
