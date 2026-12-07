using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace DriveNow.Models;

public class Booking : IValidatableObject
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a car.")]
    public int CarId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a pickup location.")]
    public int LocationId { get; set; }

    [Required(ErrorMessage = "Customer name is required.")]
    [StringLength(100, ErrorMessage = "Customer name cannot exceed 100 characters.")]
    public string CustomerName { get; set; } = string.Empty;

    // The API calls these fields pickupDate / returnDate.
    [JsonPropertyName("pickupDate")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [JsonPropertyName("returnDate")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(1);

    // ----- Helpers (not sent to the API) -----

    /// <summary>Number of rental days (at least 1).</summary>
    [JsonIgnore]
    public int Days => Math.Max(1, (EndDate.Date - StartDate.Date).Days);

    /// <summary>True while the booking has not ended yet (current or upcoming).</summary>
    [JsonIgnore]
    public bool IsActive => EndDate.Date >= DateTime.Today;

    /// <summary>True when today falls inside the booking period.</summary>
    [JsonIgnore]
    public bool IsCurrent => StartDate.Date <= DateTime.Today && EndDate.Date >= DateTime.Today;

    /// <summary>Two bookings overlap when each one starts before the other ends.</summary>
    public bool OverlapsWith(Booking other) =>
        CarId == other.CarId &&
        StartDate.Date < other.EndDate.Date &&
        EndDate.Date > other.StartDate.Date;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.Date < DateTime.Today)
            yield return new ValidationResult("Start date cannot be in the past.", new[] { nameof(StartDate) });

        if (EndDate.Date <= StartDate.Date)
            yield return new ValidationResult("End date must be after the start date.", new[] { nameof(EndDate) });
    }
}
