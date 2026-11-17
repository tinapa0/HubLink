using System;
using System.Globalization;

namespace HubLink.Models;

public class Shipment
{
    public string TrackingNumber { get; init; } = "";
    public string Origin { get; init; } = "";
    public string Destination { get; init; } = "";
    public string Status { get; init; } = "";
    public DateTime LastUpdatedUtc { get; init; }

    // Shown in the UI (local time)
    public string LastUpdatedDisplay =>
        LastUpdatedUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm");

    // Used by the CSV export (original ISO 8601 UTC format)
    public string LastUpdatedUtcText =>
        LastUpdatedUtc.ToUniversalTime()
            .ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
}