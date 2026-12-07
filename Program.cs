using DriveNow.Components;
using DriveNow.Services;
using System.Net.Security;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Authentication state (custom provider + hardcoded users, session storage)
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<CustomAuthStateProvider>());
builder.Services.AddScoped<AuthService>();

// Shared application state
builder.Services.AddScoped<AppState>();

// API services (typed HttpClients)
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "https://egolance.com/api/";

void ConfigureApiClient(HttpClient client)
{
    client.BaseAddress = new Uri(apiBaseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(15);
}

// The egolance.com server presents a certificate whose name does not match the domain
// (RemoteCertificateNameMismatch). While ApiSettings:AllowCertificateNameMismatch is true we accept
// ONLY that specific error and ONLY for egolance.com (and its subdomains, e.g. after a redirect).
var apiHost = new Uri(apiBaseUrl).Host;
var allowNameMismatch = builder.Configuration.GetValue("ApiSettings:AllowCertificateNameMismatch", false);
Console.WriteLine($"[DriveNow] Environment: {builder.Environment.EnvironmentName} | API: {apiBaseUrl} | Accept certificate name mismatch: {allowNameMismatch}");

HttpMessageHandler CreateApiHandler()
{
    var handler = new HttpClientHandler();

    if (allowNameMismatch)
    {
        handler.ServerCertificateCustomValidationCallback = (request, _, _, errors) =>
        {
            if (errors == SslPolicyErrors.None) return true;

            var host = request.RequestUri?.Host ?? string.Empty;
            var isApiHost = host.Equals(apiHost, StringComparison.OrdinalIgnoreCase) ||
                            host.EndsWith("." + apiHost, StringComparison.OrdinalIgnoreCase) ||
                            apiHost.EndsWith("." + host, StringComparison.OrdinalIgnoreCase);

            return isApiHost && errors == SslPolicyErrors.RemoteCertificateNameMismatch;
        };
    }

    return handler;
}

builder.Services.AddHttpClient<CarService>(ConfigureApiClient).ConfigurePrimaryHttpMessageHandler(CreateApiHandler);
builder.Services.AddHttpClient<BookingService>(ConfigureApiClient).ConfigurePrimaryHttpMessageHandler(CreateApiHandler);
builder.Services.AddHttpClient<LocationService>(ConfigureApiClient).ConfigurePrimaryHttpMessageHandler(CreateApiHandler);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
