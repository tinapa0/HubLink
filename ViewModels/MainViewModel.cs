using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HubLink.Models;
using HubLink.Services;

namespace HubLink.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IShipmentApiService _api;
    private readonly ICsvExportService _csv;

    private List<Shipment> _all = new();

    public ObservableCollection<Shipment> VisibleShipments { get; } = new();

    public IReadOnlyList<string> StatusOptions { get; } =
        new[] { "All", "Pending", "InTransit", "Delivered", "Exception" };

    // Set by the window; opens the Save dialog and returns the chosen path (or null if cancelled)
    public Func<Task<string?>>? PickSavePathAsync { get; set; }

    [ObservableProperty] private string _selectedStatus = "All";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RefreshCommand))]
    private bool _isLoading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string? _errorMessage;

    [ObservableProperty] private bool _isShowingStaleData;
    [ObservableProperty] private bool _isEmptyResult;
    [ObservableProperty] private string _lastLoadedText = "Not loaded yet";

    [ObservableProperty] private int _totalCount;
    [ObservableProperty] private int _pendingCount;
    [ObservableProperty] private int _inTransitCount;
    [ObservableProperty] private int _deliveredCount;
    [ObservableProperty] private int _exceptionCount;

    // Export feedback
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowExportSuccess))]
    [NotifyPropertyChangedFor(nameof(ShowExportError))]
    private string? _exportMessage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowExportSuccess))]
    [NotifyPropertyChangedFor(nameof(ShowExportError))]
    private bool _exportFailed;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
    public bool ShowExportSuccess => !string.IsNullOrEmpty(ExportMessage) && !ExportFailed;
    public bool ShowExportError => !string.IsNullOrEmpty(ExportMessage) && ExportFailed;

    public MainViewModel(IShipmentApiService api, ICsvExportService csv)
    {
        _api = api;
        _csv = csv;
    }

    partial void OnSelectedStatusChanged(string value) => ApplyFilter();

    [RelayCommand(CanExecute = nameof(CanRefresh))]
    private async Task RefreshAsync()
    {
        IsLoading = true;
        ErrorMessage = null;
        ExportMessage = null;
        try
        {
            var result = await _api.GetShipmentsAsync();

            if (result.IsSuccess)
            {
                _all = result.Shipments.ToList();
                IsShowingStaleData = false;
                IsEmptyResult = _all.Count == 0;
                LastLoadedText = $"Last successful load: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                UpdateSummary();
                ApplyFilter();
            }
            else
            {
                ErrorMessage = result.ErrorMessage;
                IsEmptyResult = false;
                IsShowingStaleData = _all.Count > 0;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private bool CanRefresh() => !IsLoading;

    [RelayCommand]
    private async Task ExportAsync()
    {
        ExportMessage = null;

        // Export exactly what is displayed under the active filter (OR-08)
        var rows = VisibleShipments.ToList();
        if (rows.Count == 0)
        {
            ExportFailed = true;
            ExportMessage = "There are no shipments to export. Nothing was saved.";
            return;
        }

        if (PickSavePathAsync is null)
        {
            ExportFailed = true;
            ExportMessage = "The save dialog is not available.";
            return;
        }

        try
        {
            var path = await PickSavePathAsync();
            if (string.IsNullOrWhiteSpace(path))
            {
                ExportFailed = false;
                ExportMessage = "Export cancelled. No file was created.";
                return;
            }

            await _csv.WriteCsvAsync(path, rows);
            ExportFailed = false;
            ExportMessage = $"Exported {rows.Count} shipment(s) to: {path}";
        }
        catch (Exception ex)
        {
            ExportFailed = true;
            ExportMessage = $"Export failed: {ex.Message}";
        }
    }

    private void ApplyFilter()
    {
        IEnumerable<Shipment> query = _all;
        if (SelectedStatus != "All")
            query = query.Where(s => s.Status == SelectedStatus);

        VisibleShipments.Clear();
        foreach (var s in query)
            VisibleShipments.Add(s);
    }

    private void UpdateSummary()
    {
        TotalCount = _all.Count;
        PendingCount = _all.Count(s => s.Status == "Pending");
        InTransitCount = _all.Count(s => s.Status == "InTransit");
        DeliveredCount = _all.Count(s => s.Status == "Delivered");
        ExceptionCount = _all.Count(s => s.Status == "Exception");
    }
}