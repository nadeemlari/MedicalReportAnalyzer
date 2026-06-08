using System.IO;
using System.Threading.Tasks;

namespace MedicalReportAnalyzer.Services;

public interface IMedicalReportParser
{
    Task<string> ParsePdfAsync(Stream pdfStream);
    Task<byte[]> ReadFileBytesAsync(Stream fileStream);
}
