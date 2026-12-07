using DriveNow.Models;

namespace DriveNow.Services;

public class BookingService : ApiServiceBase
{
    public BookingService(HttpClient http) : base(http) { }

    public Task<ApiResult<List<Booking>>> GetAllAsync() => GetAsync<List<Booking>>("bookings");

    public Task<ApiResult<Booking>> GetByIdAsync(int id) => GetAsync<Booking>($"bookings/{id}");

    public Task<ApiResult<Booking>> CreateAsync(Booking booking) => SendAsync<Booking>(HttpMethod.Post, "bookings", booking);

    public Task<ApiResult> DeleteAsync(int id) => SendDeleteAsync($"bookings/{id}");
}
