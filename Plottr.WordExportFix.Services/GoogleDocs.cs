using Google.Apis.Auth.OAuth2;
using Google.Apis.Docs.v1;
using Google.Apis.Docs.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Microsoft.UI;
using Microsoft.Windows.Storage.Pickers;
using Plottr.WordExportFix.ServiceContracts;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Plottr.WordExportFix.Services
{
    public class GoogleDocs : IGoogleDocs
    {
        public bool Status { get; set; }

        public string FilePath { get; set; }

        private DocsService _service;

        private Document _document;

        public async Task ReadCorruptFile()
        {
            var openPicker = new FileOpenPicker(new WindowId())
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
                CommitButtonText = "Choose selected files",
                FileTypeFilter = { ".docx", ".doc" },
                ViewMode = PickerViewMode.List,
            };

            var result = await openPicker.PickSingleFileAsync();

            if (result is not null)
            {
                Status = true;
                FilePath = result.Path;
                //var content = await File.ReadAllTextAsync(result.Path);

                UserCredential credential;
                await using (var stream = new FileStream("path/to/client_secret.json", FileMode.Open, FileAccess.Read))
                {
                    var googleClientSecrets = await GoogleClientSecrets.FromStreamAsync(stream);

                    credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                        googleClientSecrets.Secrets,
                        [DocsService.Scope.Documents],
                        "user",
                        CancellationToken.None,
                        new FileDataStore("token.json", true)).Result;
                }

                _service = new DocsService(new BaseClientService.Initializer
                {
                    HttpClientInitializer = credential,
                    ApplicationName = "Plottr Word Fix",
                });

                var document = await _service.Documents.Get(result.Path).ExecuteAsync();

                _document = document;
            }
            else
            {
                Status = false;
            }
        }

        public async Task SaveFixedFile()
        {
            var newDoc = new Document()
            {
                DocumentId = FilePath.Replace(".docx", "2.docx"),
                Body = _document.Body,
                DocumentStyle = _document.DocumentStyle
            };

            await _service.Documents.Create(newDoc).ExecuteAsync(CancellationToken.None);
        }
    }
}
