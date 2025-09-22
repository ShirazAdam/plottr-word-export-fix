using CommunityToolkit.Mvvm.Input;
using Plottr.WordExportFix.MainSoftware.Models;
using Plottr.WordExportFix.ServiceContract;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Plottr.WordExportFix.MainSoftware.ViewModels
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        //private bool Set<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
        //{
        //    if (Equals(storage, value))
        //    {
        //        return false;
        //    }

        //    storage = value;
        //    OnPropertyChanged(propertyName);
        //    return true;
        //}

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
        private readonly IGoogleDocs _googleDocs;

        public MainModel Model
        {
            get => _model;
            set
            {
                if (_model == value) return;

                _model = value;

                OnPropertyChanged(string.Empty);
            }
        }

        public MainViewModel(IGoogleDocs googleDocs)
        {
            BrowseButtonCommand = new RelayCommand(BrowseButton);
            _googleDocs = googleDocs;
        }

        private void BrowseButton()
        {
            _googleDocs.ReadCorruptFile();
            ProgressTextBlock = "File processed. Saving fixed file...";

            _googleDocs.SaveFixedFile();
            ProgressTextBlock = "Fixed file saved.";
        }
    }
}
