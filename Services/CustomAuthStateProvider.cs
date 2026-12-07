using System.Security.Claims;
using DriveNow.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace DriveNow.Services;

/// <summary>Keeps the logged-in user in the browser's session storage (per tab).</summary>
public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private const string StorageKey = "drivenow-user";
    private static readonly AuthenticationState Anonymous = new(new ClaimsPrincipal(new ClaimsIdentity()));

    private readonly ProtectedSessionStorage _storage;

    public CustomAuthStateProvider(ProtectedSessionStorage storage)
    {
        _storage = storage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var result = await _storage.GetAsync<UserSession>(StorageKey);
            if (result.Success && result.Value is not null)
            {
                return new AuthenticationState(CreatePrincipal(result.Value));
            }
        }
        catch (Exception)
        {
            // Storage not available yet or the stored value is invalid: treat as logged out.
        }

        return Anonymous;
    }

    public async Task SignInAsync(UserSession session)
    {
        await _storage.SetAsync(StorageKey, session);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(CreatePrincipal(session))));
    }

    public async Task SignOutAsync()
    {
        await _storage.DeleteAsync(StorageKey);
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous));
    }

    private static ClaimsPrincipal CreatePrincipal(UserSession session)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, session.Username),
            new Claim("display", session.DisplayName),
            new Claim(ClaimTypes.Role, session.Role)
        };

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "DriveNowSession"));
    }
}
