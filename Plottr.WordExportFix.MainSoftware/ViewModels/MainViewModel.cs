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

        public string? SecretsLocationTextBox
        {
            get => Model.SecretsLocation;
            set
            {
                Model.SecretsLocation = value;
                OnPropertyChanged();
            }
        }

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

        public IAsyncRelayCommand BrowseDocumentButtonCommand { get; set; }

        public IAsyncRelayCommand BrowseSecretsButtonCommand { get; set; }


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
            _googleDocs = googleDocs;
            _googleDocs.WindowId = WindowId;

            BrowseDocumentButtonCommand = new AsyncRelayCommand(BrowseDocument);
            BrowseSecretsButtonCommand = new AsyncRelayCommand(BrowseSecrets);
        }

        private async Task BrowseDocument()
        {
            await _googleDocs.ReadCorruptFile();
            ProgressTextBlock = _googleDocs.Status ? "File read..." : $"Failed to read file... {_googleDocs.ErrorMessage}";

            if (!_googleDocs.Status) return;

            FileLocationTextBox = _googleDocs.FilePath;

            await _googleDocs.SaveFixedFile();
            ProgressTextBlock = _googleDocs.Status ? "Fixed file saved." : $"Failed to save file...{_googleDocs.ErrorMessage}";
        }

        private async Task BrowseSecrets()
        {
            await _googleDocs.ReadSecretsFile();
            ProgressTextBlock = _googleDocs.Status ? "File read..." : $"Failed to read file... {_googleDocs.ErrorMessage}";

            if (!_googleDocs.Status) return;

            SecretsLocationTextBox = _googleDocs.FilePath;
        }

    }
}
