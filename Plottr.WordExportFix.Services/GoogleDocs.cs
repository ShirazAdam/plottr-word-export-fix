using Microsoft.UI;
using Microsoft.Windows.Storage.Pickers;
using Plottr.WordExportFix.ServiceContracts;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Plottr.WordExportFix.Services
{
    public class GoogleDocs : IGoogleDocs
    {
        public bool Status { get; set; }

        public string FilePath { get; set; }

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
                var content = await File.ReadAllTextAsync(result.Path);
            }
            else
            {
                Status = false;
            }
        }

        public async Task SaveFixedFile()
        {
            //throw new NotImplementedException();
        }
    }
}
