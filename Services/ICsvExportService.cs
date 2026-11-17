using System.Collections.Generic;
using System.Threading.Tasks;
using HubLink.Models;

namespace HubLink.Services;

public interface ICsvExportService
{
    string BuildCsv(IEnumerable<Shipment> shipments);
    Task WriteCsvAsync(string path, IEnumerable<Shipment> shipments);
}