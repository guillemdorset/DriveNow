namespace DriveNow.Models;

/// <summary>Result of an API call without data (e.g. DELETE).</summary>
public class ApiResult
{
    public bool Success { get; init; }
    public int StatusCode { get; init; }
    public string? Error { get; init; }
    public bool IsConflict => StatusCode == 409;
}

/// <summary>Result of an API call that returns data.</summary>
public class ApiResult<T> : ApiResult
{
    public T? Data { get; init; }

    public static ApiResult<T> Ok(T? data, int statusCode = 200) =>
        new() { Success = true, Data = data, StatusCode = statusCode };

    public static ApiResult<T> Failure(int statusCode, string error) =>
        new() { Success = false, StatusCode = statusCode, Error = error };
}
