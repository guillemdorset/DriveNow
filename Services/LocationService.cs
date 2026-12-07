
using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>Read-only: locations can only be listed and viewed.</summary>
public class LocationService : ApiServiceBase
{
    public LocationService(HttpClient http) : base(http) { }

    public Task<ApiResult<List<Location>>> GetAllAsync() => GetAsync<List<Location>>("locations");

    public Task<ApiResult<Location>> GetByIdAsync(int id) => GetAsync<Location>($"locations/{id}");
}
