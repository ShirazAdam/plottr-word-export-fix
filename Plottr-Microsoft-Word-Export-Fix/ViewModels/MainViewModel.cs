using CommunityToolkit.Mvvm.Input;
using Plottr_Microsoft_Word_Export_Fix.Models;
using System.Windows.Input;

namespace Plottr_Microsoft_Word_Export_Fix.ViewModels
{
    public class MainViewModel : BindableBase
    {
        public string? FileLocationTextBox
        {
            get => Model.FileLocation;
            set
            {
                Model.FileLocation = value;
                OnPropertyChanged();
            }
        }

        public string? ProgressTextBlock
        {
            get => Model.Progress;
            set
            {
                Model.Progress = value;
                OnPropertyChanged();
            }
        }

        public ICommand BrowseButtonCommand { get; set; }

        private MainModel _model = new();

        public MainModel Model
        {
            get => _model;
            set
            {
                if (_model == value) return;

                _model = value;
                //RefreshOrders();

                OnPropertyChanged(string.Empty);
            }
        }

        public MainViewModel()
        {
            BrowseButtonCommand = new RelayCommand(BrowseButton);
        }

        private void BrowseButton()
        {
        }
    }
}
