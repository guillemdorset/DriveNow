namespace DriveNow.Models;

/// <summary>Rental branch as returned by the Locations API (id, branchName, city, county).</summary>
public class Location
{
    public int Id { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string County { get; set; } = string.Empty;
}
