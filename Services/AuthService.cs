// Login service  
// If the entered user matches, it updates the MainLayout and showsthe home page.

using DriveNow.Models;

namespace DriveNow.Services;

public class AuthService
{
    private record AppUser(string Username, string Password, string DisplayName, string Role);

    // Hardcoded users (allowed by the brief)
    private static readonly List<AppUser> Users = new()
    {
        new("admin", "admin123", "Administrator", "Admin"),
        new("staff", "staff123", "Staff Member", "Staff")
    };

    private readonly CustomAuthStateProvider _authProvider;

    public AuthService(CustomAuthStateProvider authProvider)
    {
        _authProvider = authProvider;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        var user = Users.FirstOrDefault(u =>
            string.Equals(u.Username, username?.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);

        if (user is null) return false;

        await _authProvider.SignInAsync(new UserSession
        {
            Username = user.Username,
            DisplayName = user.DisplayName,
            Role = user.Role
        });

        return true;
    }

    public Task LogoutAsync() => _authProvider.SignOutAsync();
}
