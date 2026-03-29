using System.ComponentModel.DataAnnotations;

namespace BusTicketBooking.DTOs.Route;

public class CreateRouteDto
{
    [Required, MaxLength(100)]
    public string Origin { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Destination { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int DistanceKm { get; set; }

    [Range(1, 1440)]
    public int EstimatedDurationMinutes { get; set; }
}

public class UpdateRouteDto
{
    [MaxLength(100)]
    public string? Origin { get; set; }

    [MaxLength(100)]
    public string? Destination { get; set; }

    [Range(1, 10000)]
    public int? DistanceKm { get; set; }

    [Range(1, 1440)]
    public int? EstimatedDurationMinutes { get; set; }

    public bool? IsActive { get; set; }
}

public class RouteDto
{
    public int Id { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public int DistanceKm { get; set; }
    public int EstimatedDurationMinutes { get; set; }
    public bool IsActive { get; set; }
    public int TripCount { get; set; }
}
