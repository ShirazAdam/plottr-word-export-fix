using CommunityToolkit.Mvvm.Input;
using Microsoft.UI;
using Plottr.WordExportFix.MainSoftware.Models;
using Plottr.WordExportFix.ServiceContracts;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Plottr.WordExportFix.MainSoftware.ViewModels
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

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
            get => Model.Progress.ToString();
            set
            {
                Model.Progress.AppendLine($"{DateTime.UtcNow:HH:mm:ss - dd/MM/yyyy}");
                Model.Progress.AppendLine(value);
                Model.Progress.AppendLine();
                OnPropertyChanged();
            }
        }

        public IAsyncRelayCommand BrowseButtonCommand { get; set; }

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

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        public WindowId WindowId { get; set; }

        private MainModel _model = new();

        private readonly IGoogleDocs _googleDocs;

        public MainViewModel(IGoogleDocs googleDocs)
        {
            BrowseButtonCommand = new AsyncRelayCommand(BrowseButton);
            _googleDocs = googleDocs;
            _googleDocs.WindowId = WindowId;

        }

        private async Task BrowseButton()
        {
            await _googleDocs.ReadCorruptFile();
            ProgressTextBlock = _googleDocs.Status ? "File read..." : $"Failed to read file... {_googleDocs.ErrorMessage}";

            ProgressTextBlock = Windows.Storage.ApplicationData.Current.LocalFolder.Path;

            if (!_googleDocs.Status) return;

            FileLocationTextBox = _googleDocs.FilePath;

            await _googleDocs.SaveFixedFile();
            ProgressTextBlock = _googleDocs.Status ? "Fixed file saved." : $"Failed to save file...{_googleDocs.ErrorMessage}";
        }
    }
}
