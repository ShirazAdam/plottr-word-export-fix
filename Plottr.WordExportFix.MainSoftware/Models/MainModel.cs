using System.Text;

namespace Plottr.WordExportFix.MainSoftware.Models
{
    public class MainModel
    {
        public string? FileLocation { get; set; }

        public StringBuilder Progress { get; set; } = new();

        public string? SecretsLocation { get; set; }
    }
}
