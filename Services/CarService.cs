using DriveNow.Models;

namespace DriveNow.Services;

public class CarService : ApiServiceBase
{
    public CarService(HttpClient http) : base(http) { }

    public Task<ApiResult<List<Car>>> GetAllAsync() => GetAsync<List<Car>>("cars");

    public Task<ApiResult<Car>> GetByIdAsync(int id) => GetAsync<Car>($"cars/{id}");

    public Task<ApiResult<Car>> CreateAsync(Car car) => SendAsync<Car>(HttpMethod.Post, "cars", car);

    public Task<ApiResult<Car>> UpdateAsync(Car car) => SendAsync<Car>(HttpMethod.Put, $"cars/{car.Id}", car);

    public Task<ApiResult> DeleteAsync(int id) => SendDeleteAsync($"cars/{id}");
}
