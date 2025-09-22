using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Plottr.WordExportFix.MainSoftware.ViewModels;
using Plottr.WordExportFix.ServiceContracts;
using Plottr.WordExportFix.Services;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Plottr.WordExportFix.MainSoftware
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public sealed partial class App
    {
        private Window? _window;

        public IServiceProvider Services { get; }


        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            Services = ConfigureServices();

            InitializeComponent();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            //_window = new MainWindow();
            _window = Current.Services.GetRequiredService<MainWindow>();
            _window.Activate();
        }

        public new static App Current => (App)Application.Current;

        /// <summary>
        /// Configures the services for the application.
        /// </summary>
        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            services.AddSingleton<IGoogleDocs, GoogleDocs>();
            services.AddSingleton<MainWindow>();
            services.AddTransient<MainViewModel>();

            return services.BuildServiceProvider();
        }
    }
}
