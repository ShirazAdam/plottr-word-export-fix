using Google.Apis.Auth.OAuth2;
using Google.Apis.Docs.v1;
using Google.Apis.Docs.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Microsoft.UI;
using Microsoft.Windows.Storage.Pickers;
using Plottr.WordExportFix.ServiceContracts;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Plottr.WordExportFix.Services
{
    public class GoogleDocs : IGoogleDocs
    {
        public bool Status { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;

        public WindowId WindowId { get; set; }

        private DocsService _service;

        private Document _document;

        private UserCredential _credential;

        //Get from Google Cloud Console
        private string _pathToClientSecretJson;
        //$"{Windows.Storage.ApplicationData.Current.LocalFolder.Path}/path/to/client_secret.json";

        private const string User = "user";

        private const string JsonToken = "token.json";

        public async Task ReadCorruptFile()
        {
            Status = false;
            FilePath = string.Empty;

            var openPicker = new FileOpenPicker(WindowId)
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
                CommitButtonText = "Choose file",
                FileTypeFilter = { ".docx", ".doc" },
                ViewMode = PickerViewMode.List
            };

            var result = await openPicker.PickSingleFileAsync();

            if (result is not null)
            {
                try
                {
                    FilePath = result.Path;

                    await using (var stream = new FileStream(_pathToClientSecretJson, FileMode.Open, FileAccess.Read))
                    {
                        var googleClientSecrets = await GoogleClientSecrets.FromStreamAsync(stream);

                        _credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                            googleClientSecrets.Secrets,
                            [DocsService.Scope.Documents],
                            User,
                            CancellationToken.None,
                            new FileDataStore(JsonToken, true));
                    }

                    _service = new DocsService(new BaseClientService.Initializer
                    {
                        HttpClientInitializer = _credential,
                        ApplicationName = "Plottr Word Fix",
                    });

                    var document = await _service.Documents.Get(result.Path).ExecuteAsync(CancellationToken.None);

                    _document = document;

                    Status = true;
                }
                catch (Exception e)
                {
                    Debug.WriteLine(e);
                    ErrorMessage = $"Failed to initialise Google Docs service: {e}";
                    Status = false;
                }
            }
            else
            {
                Status = false;
                ErrorMessage = "No file selected";
            }
        }

        public async Task SaveFixedFile()
        {
            if (!Path.Exists(FilePath))
            {
                Status = false;
                FilePath = string.Empty;
                ErrorMessage = "File path does not exist";
                return;
            }

            var extension = Path.GetExtension(FilePath);

            try
            {
                var newDoc = new Document()
                {
                    DocumentId = FilePath!.Replace(extension!, $" (fixed at {DateTime.UtcNow:HHmmss-ddMMyyyy}){extension}"),
                    Body = _document.Body,
                    DocumentStyle = _document.DocumentStyle,
                    ETag = _document.ETag,
                    Title = $"{_document.Title} (Fixed)",
                    Footers = _document.Footers,
                    Footnotes = _document.Footnotes,
                    Headers = _document.Headers,
                    InlineObjects = _document.InlineObjects,
                    Lists = _document.Lists,
                    NamedStyles = _document.NamedStyles,
                    PositionedObjects = _document.PositionedObjects,
                    RevisionId = _document.RevisionId,
                    SuggestionsViewMode = _document.SuggestionsViewMode,
                    SuggestedDocumentStyleChanges = _document.SuggestedDocumentStyleChanges,
                    SuggestedNamedStylesChanges = _document.SuggestedNamedStylesChanges,
                    NamedRanges = _document.NamedRanges,
                    Tabs = _document.Tabs
                };

                await _service.Documents.Create(newDoc).ExecuteAsync(CancellationToken.None);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e);
                ErrorMessage = $"Failed to create a new Microsoft Word document locally using Google Docs service: {e}";
                Status = false;
            }
        }

        public async Task ReadSecretsFile()
        {
            Status = false;
            FilePath = string.Empty;

            var openPicker = new FileOpenPicker(WindowId)
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
                CommitButtonText = "Choose file",
                FileTypeFilter = { ".json" },
                ViewMode = PickerViewMode.List,
            };

            var result = await openPicker.PickSingleFileAsync();

            if (result is not null)
            {
                try
                {
                    _pathToClientSecretJson = result.Path;

                    await using (var stream = new FileStream(_pathToClientSecretJson, FileMode.Open, FileAccess.Read))
                    {
                        var googleClientSecrets = await GoogleClientSecrets.FromStreamAsync(stream);

                        _credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
                            googleClientSecrets.Secrets,
                            [DocsService.Scope.Documents],
                            User,
                            CancellationToken.None,
                            new FileDataStore(JsonToken, true));
                    }

                    Status = true;
                    FilePath = _pathToClientSecretJson;
                }
                catch (Exception e)
                {
                    Debug.WriteLine(e);
                    ErrorMessage = $"Failed to initialise Google Docs service: {e}";
                    Status = false;
                }
            }
            else
            {
                Status = false;
                ErrorMessage = "No file selected";
            }
        }
    }
}
