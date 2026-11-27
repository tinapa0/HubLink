# HubLink - Regional Logistics Data Exchange

ITSD81 Performance Task 5

HubLink is an Avalonia (MVVM) desktop client that retrieves shipment data
from the HubLink REST API, filters and summarizes it, and exports it to CSV.

## Requirements
- Windows 10/11 x64
- .NET 8 SDK (or newer)
- The instructor-provided HubLink local server running
s
## 1. Start the API service
1. Extract the instructor's HubLink-PT5-Local-Server zip.
2. Double-click `Start-HubLink.cmd` and keep the window open.
   (If port 5080 is busy, use `Start-HubLink-5081.cmd` and update BaseUrl.)

## 2. Configure the application
Edit `appsettings.json`:

| Setting | Meaning | Normal value |
|---|---|---|
| BaseUrl | API service address | http://127.0.0.1:5080 |
| EndpointPath | API endpoint path | /api/shipments |
| BranchCode | Branch identifier | BR-001 |
| ExtraQuery | Extra query string (test modes only) | (empty) |
| TimeoutSeconds | Request timeout | 8 |

To test failures, set EndpointPath to `/api/test/shipments` and ExtraQuery to
`mode=server-error`, `mode=bad-request`, `mode=invalid-json`, `mode=empty`,
or `mode=delay`. Restore the normal values afterwards.

## 3. Restore dependencies and run
    dotnet restore
    dotnet run

(or open HubLink.slnx in Visual Studio and press F5)

## 4. Using the app
- Shipments load on startup. Use Refresh (or Retry after an error) to reload.
- Use the Status dropdown to filter the list. The summary always covers all
  retrieved shipments.
- Export CSV saves exactly the shipments currently displayed.

## Project structure
- Models/ - application models, API DTOs, fetch result
- Services/ - HTTP/JSON service, CSV export service, settings loader
- ViewModels/ - MainViewModel (state, filtering, commands)
- MainWindow.axaml - view (XAML only)

## Acknowledgment of AI assistance
We used an AI assistant (Claude by Anthropic) for guidance on project
structure, and for drafts of the service, ViewModel, XAML, and CSV code.
We tested the application against the instructor-provided API and reviewed
and understand the submitted code.