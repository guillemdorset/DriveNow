using System.Net;
using System.Text.Json;
using DriveNow.Models;

namespace DriveNow.Services;

/// <summary>
/// Shared HttpClient logic: sends the request, turns failures into friendly messages
/// and never throws to the UI.
/// </summary>
public abstract class ApiServiceBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly string[] WrapperNames = { "data", "items", "results", "value", "Data", "Items", "Results", "Value" };

    protected HttpClient Http { get; }

    protected ApiServiceBase(HttpClient http)
    {
        Http = http;
    }

    protected Task<ApiResult<T>> GetAsync<T>(string url) =>
        SendAsync<T>(HttpMethod.Get, url, null);

    protected async Task<ApiResult> SendDeleteAsync(string url) =>
        await SendAsync<object>(HttpMethod.Delete, url, null);

    protected async Task<ApiResult<T>> SendAsync<T>(HttpMethod method, string url, object? body)
    {
        try
        {
            using var request = new HttpRequestMessage(method, url);
            if (body is not null)
            {
                request.Content = JsonContent.Create(body, body.GetType(), options: JsonOptions);
            }

            using var response = await Http.SendAsync(request);
            var text = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<T>.Failure((int)response.StatusCode, BuildErrorMessage(response.StatusCode, text));
            }

            if (typeof(T) == typeof(object))
            {
                return ApiResult<T>.Ok(default, (int)response.StatusCode);
            }

            return ApiResult<T>.Ok(Deserialize<T>(text), (int)response.StatusCode);
        }
        catch (TaskCanceledException)
        {
            return ApiResult<T>.Failure(0, "The server took too long to respond. Please try again.");
        }
        catch (HttpRequestException ex)
        {
            // The technical reason (DNS, SSL, connection refused...) helps to diagnose setup problems.
            var reason = ex.InnerException?.Message ?? ex.Message;
            Console.WriteLine($"[API] {method} {Http.BaseAddress}{url} failed: {ex}");
            return ApiResult<T>.Failure(0, $"We couldn't reach the server. Check your connection and try again. ({reason})");
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            return ApiResult<T>.Failure(0, "The server returned data in an unexpected format.");
        }
    }

    /// <summary>Accepts a plain JSON payload or one wrapped in { "data": ... } / { "items": ... }.</summary>
    private static T? Deserialize<T>(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return default;

        using var doc = JsonDocument.Parse(text);
        var root = doc.RootElement;

        if (root.ValueKind == JsonValueKind.Object)
        {
            foreach (var name in WrapperNames)
            {
                if (root.TryGetProperty(name, out var inner) &&
                    (inner.ValueKind == JsonValueKind.Array || inner.ValueKind == JsonValueKind.Object))
                {
                    return inner.Deserialize<T>(JsonOptions);
                }
            }
        }

        return root.Deserialize<T>(JsonOptions);
    }

    private static string BuildErrorMessage(HttpStatusCode status, string body)
    {
        var detail = ExtractMessage(body);

        if (status == HttpStatusCode.Conflict)
            return detail ?? "This action conflicts with existing data.";
        if (status == HttpStatusCode.BadRequest || status == HttpStatusCode.UnprocessableEntity)
            return detail ?? "The details provided are not valid. Please check them and try again.";
        if (status == HttpStatusCode.NotFound)
            return detail ?? "The requested item could not be found.";
        if ((int)status >= 500)
            return "The server ran into a problem. Please try again later.";

        return detail ?? $"The request failed ({(int)status}).";
    }

    private static string? ExtractMessage(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return null;

        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.String) return root.GetString();

            if (root.ValueKind == JsonValueKind.Object)
            {
                string? main = null;
                foreach (var name in new[] { "message", "detail", "error", "title", "Message", "Error" })
                {
                    if (root.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.String)
                    {
                        main = p.GetString();
                        break;
                    }
                }

                // ASP.NET validation problems: { "title": "...", "errors": { "Field": ["message"] } }
                var details = new List<string>();
                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    foreach (var field in errors.EnumerateObject())
                    {
                        var messages = field.Value.ValueKind == JsonValueKind.Array
                            ? field.Value.EnumerateArray().Select(m => m.ToString())
                            : new[] { field.Value.ToString() };
                        details.Add($"{field.Name}: {string.Join(", ", messages)}");
                    }
                }

                if (details.Count > 0)
                    return $"{main ?? "Validation failed."} {string.Join(" · ", details)}";

                return main;
            }

            return null;
        }
        catch (JsonException)
        {
            var text = body.Trim();
            return text.Length is > 0 and <= 200 && !text.StartsWith('<') ? text : null;
        }
    }
}
