using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>
/// Small shared state for the user's session (one instance per browser circuit):
/// - DataChanged tells other components (e.g. the menu badge) to refresh after a booking/car change.
/// - Locations are read-only, so they are cached and shared between the Dashboard and Locations pages.
/// </summary>
public class AppState
{
    public event Action? DataChanged;

    public List<Location>? Locations { get; set; }

    public void NotifyDataChanged() => DataChanged?.Invoke();
}
