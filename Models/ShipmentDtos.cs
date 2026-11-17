using System;
using System.Collections.Generic;

namespace HubLink.Models;

public class ShipmentResponseDto
{
    public string? BranchCode { get; set; }
    public List<ShipmentDto>? Shipments { get; set; }
}

public class ShipmentDto
{
    public string? TrackingNumber { get; set; }
    public string? BranchCode { get; set; }
    public string? Origin { get; set; }
    public string? Destination { get; set; }
    public string? Status { get; set; }
    public DateTime? LastUpdatedUtc { get; set; }
}