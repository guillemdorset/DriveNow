namespace DriveNow.Models;

/// <summary>What we keep in session storage once a user has logged in.</summary>
public class UserSession
{
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
