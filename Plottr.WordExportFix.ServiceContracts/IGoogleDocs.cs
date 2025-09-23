using Microsoft.UI;
using System.Threading.Tasks;

namespace Plottr.WordExportFix.ServiceContracts;

public interface IGoogleDocs
{
    bool Status { get; set; }

    string ErrorMessage { get; set; }

    string FilePath { get; set; }

    WindowId WindowId { get; set; }

    Task ReadCorruptFile();

    Task SaveFixedFile();

    Task ReadSecretsFile();
}