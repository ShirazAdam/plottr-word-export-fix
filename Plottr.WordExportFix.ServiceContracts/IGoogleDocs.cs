namespace Plottr.WordExportFix.ServiceContract;

public interface IGoogleDocs
{
    void ReadCorruptFile();

    void SaveFixedFile();
}