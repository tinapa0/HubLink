using System.Threading;
using System.Threading.Tasks;
using HubLink.Models;

namespace HubLink.Services;

public interface IShipmentApiService
{
    Task<FetchResult> GetShipmentsAsync(CancellationToken cancellationToken = default);
}