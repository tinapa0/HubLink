using System.Collections.Generic;

namespace HubLink.Models;

public class FetchResult
{
    public bool IsSuccess { get; private init; }
    public IReadOnlyList<Shipment> Shipments { get; private init; } = new List<Shipment>();
    public string? ErrorMessage { get; private init; }

    // Success with zero shipments is still IsSuccess = true (empty, NOT an error)
    public static FetchResult Success(IReadOnlyList<Shipment> shipments) =>
        new() { IsSuccess = true, Shipments = shipments };

    public static FetchResult Failure(string message) =>
        new() { IsSuccess = false, ErrorMessage = message };
}