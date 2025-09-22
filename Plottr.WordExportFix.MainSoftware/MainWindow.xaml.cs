using Microsoft.Extensions.DependencyInjection;
using Plottr.WordExportFix.MainSoftware.ViewModels;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Plottr.WordExportFix.MainSoftware
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow
    {
        public MainViewModel MainViewModel { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            MainViewModel = App.Current.Services.GetRequiredService<MainViewModel>();
        }
    }
}
