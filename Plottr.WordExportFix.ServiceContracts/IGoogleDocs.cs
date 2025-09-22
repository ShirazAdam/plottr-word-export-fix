using System.Threading.Tasks;

namespace Plottr.WordExportFix.ServiceContracts;

public interface IGoogleDocs
{
    bool Status { get; set; }

    string FilePath { get; set; }

    Task ReadCorruptFile();

    Task SaveFixedFile();
}