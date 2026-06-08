using System.IO;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;

namespace MedicalReportAnalyzer.Services;

public class MedicalReportParser : IMedicalReportParser
{
    public async Task<string> ParsePdfAsync(Stream pdfStream)
    {
        using var memoryStream = new MemoryStream();
        await pdfStream.CopyToAsync(memoryStream);
        memoryStream.Position = 0;

        var sb = new StringBuilder();
        using (var document = PdfDocument.Open(memoryStream.ToArray()))
        {
            foreach (var page in document.GetPages())
            {
                sb.AppendLine(page.Text);
            }
        }
        return sb.ToString();
    }

    public async Task<byte[]> ReadFileBytesAsync(Stream fileStream)
    {
        using var memoryStream = new MemoryStream();
        await fileStream.CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }
}
