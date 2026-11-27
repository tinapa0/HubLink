# HubLink Verification Checklist

Tested on: 11/17/2026 to 11/26/2026, Windows 11 Home (Version 25H2), .NET 10.0.401, local server on port 5080

| ID | Scenario | How it was checked | Result | Notes |
|---|---|---|---|---|
| AC-01 | Retrieve BR-001 shipments | Ran app with normal settings; compared with API JSON in browser | Verified | 5 rows shown, matches API JSON |
| AC-02 | Status filters | Selected each status and All | Verified | 2 / 1 / 1 / 1 / 5 rows |
| AC-03 | Summary counts | Compared to the JSON in the browser; filtered while watching summary | Verified | 5 / 1 / 2 / 1 / 1, unchanged by filter |
| AC-04 | Refresh and loading state | Clicked Refresh with mode=delay | Partial | Loading text, progress bar and disabled Refresh button observed; window responsiveness still to be confirmed |
| AC-05 | Unreachable, timeout, HTTP error | Stopped server; mode=server-error, mode=bad-request, mode=delay | Verified | Unreachable, HTTP 500, HTTP 400 and 8-second timeout all showed red errors; retry works; stale-data banner shown |
| AC-06 | Empty and invalid response | BR-999 (empty); mode=invalid-json | Verified | Empty branch handled as no data, no error; invalid JSON showed a red error |
| AC-07 | Export with filter | Exported InTransit, opened raw CSV in a text editor | Verified | 2 data rows, header correct, quoting correct |
| AC-08 | Export failure | Temporary invalid export path (nonexistent folder) | Verified | Red "Export failed" banner shown; no success message |

Screenshots supporting these results are in the `evidence/` folder.