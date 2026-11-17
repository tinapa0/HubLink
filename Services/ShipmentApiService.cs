using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using HubLink.Models;

namespace HubLink.Services;

public class ShipmentApiService : IShipmentApiService
{
    private readonly HttpClient _http;
    private readonly AppSettings _settings;

    private static readonly JsonSerializerOptions JsonOptions =
        new() { PropertyNameCaseInsensitive = true };

    public ShipmentApiService(HttpClient http, AppSettings settings)
    {
        _http = http;
        _settings = settings;
        // We control the timeout ourselves with a CancellationTokenSource
        _http.Timeout = Timeout.InfiniteTimeSpan;
    }

    private string BuildUrl()
    {
        var url = $"{_settings.BaseUrl.TrimEnd('/')}/{_settings.EndpointPath.TrimStart('/')}" +
                  $"?branchCode={Uri.EscapeDataString(_settings.BranchCode)}";
        if (!string.IsNullOrWhiteSpace(_settings.ExtraQuery))
            url += "&" + _settings.ExtraQuery.TrimStart('&');
        return url;
    }

    public async Task<FetchResult> GetShipmentsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var timeoutCts =
                CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(_settings.TimeoutSeconds));

            using var response = await _http.GetAsync(BuildUrl(), timeoutCts.Token);

            // OR-05: unsuccessful HTTP status is a failure
            if (!response.IsSuccessStatusCode)
            {
                return FetchResult.Failure(
                    $"The service returned an error: HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).");
            }

            var json = await response.Content.ReadAsStringAsync(timeoutCts.Token);
            var dto = JsonSerializer.Deserialize<ShipmentResponseDto>(json, JsonOptions);

            if (dto?.Shipments is null)
                return FetchResult.Failure("The response did not contain the expected shipment data.");

            var shipments = new List<Shipment>();
            foreach (var s in dto.Shipments)
            {
                if (s is null ||
                    string.IsNullOrWhiteSpace(s.TrackingNumber) ||
                    string.IsNullOrWhiteSpace(s.Status) ||
                    s.LastUpdatedUtc is null)
                {
                    return FetchResult.Failure("The response contained incomplete shipment records.");
                }

                shipments.Add(new Shipment
                {
                    TrackingNumber = s.TrackingNumber,
                    Origin = s.Origin ?? "",
                    Destination = s.Destination ?? "",
                    Status = s.Status,
                    LastUpdatedUtc = s.LastUpdatedUtc.Value
                });
            }

            // OR-07: zero shipments is still a SUCCESS
            return FetchResult.Success(shipments);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return FetchResult.Failure(
                $"The request timed out after {_settings.TimeoutSeconds} seconds.");
        }
        catch (OperationCanceledException)
        {
            return FetchResult.Failure("The request was cancelled.");
        }
        catch (HttpRequestException)
        {
            return FetchResult.Failure(
                "Could not reach the shipment service. Check that it is running and the address is correct.");
        }
        catch (JsonException)
        {
            return FetchResult.Failure("The service returned data that could not be read (invalid JSON).");
        }
    }
}