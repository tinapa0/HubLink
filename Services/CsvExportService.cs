using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using HubLink.Models;

namespace HubLink.Services;

public class CsvExportService : ICsvExportService
{
    private const string Header = "TrackingNumber,Origin,Destination,Status,LastUpdatedUtc";

    public string BuildCsv(IEnumerable<Shipment> shipments)
    {
        var sb = new StringBuilder();
        sb.Append(Header).Append("\r\n");
        foreach (var s in shipments)
        {
            sb.Append(Escape(s.TrackingNumber)).Append(',')
              .Append(Escape(s.Origin)).Append(',')
              .Append(Escape(s.Destination)).Append(',')
              .Append(Escape(s.Status)).Append(',')
              .Append(Escape(s.LastUpdatedUtcText)).Append("\r\n");
        }
        return sb.ToString();
    }

    public async Task WriteCsvAsync(string path, IEnumerable<Shipment> shipments)
    {
        var content = BuildCsv(shipments);
        // UTF-8 with BOM so Excel reads special characters correctly
        await File.WriteAllTextAsync(path, content, new UTF8Encoding(true));
    }

    // Wrap in quotes if the value has a comma, quote, or line break; double any quotes.
    private static string Escape(string? value)
    {
        value ??= "";
        bool needsQuotes = value.Contains(',') || value.Contains('"') ||
                           value.Contains('\n') || value.Contains('\r');
        if (!needsQuotes) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}