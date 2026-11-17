using System;
using System.IO;
using System.Text.Json;

namespace HubLink.Services;

public class AppSettings
{
    public string BaseUrl { get; set; } = "http://127.0.0.1:5080";
    public string EndpointPath { get; set; } = "/api/shipments";
    public string BranchCode { get; set; } = "BR-001";
    public string ExtraQuery { get; set; } = "";
    public int TimeoutSeconds { get; set; } = 8;

    private class Root { public AppSettings? HubLink { get; set; } }

    public static AppSettings Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path)) return new AppSettings();

        var json = File.ReadAllText(path);
        var root = JsonSerializer.Deserialize<Root>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        return root?.HubLink ?? new AppSettings();
    }
}