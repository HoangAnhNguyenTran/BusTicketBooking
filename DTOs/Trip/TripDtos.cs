using System.ComponentModel.DataAnnotations;

namespace BusTicketBooking.DTOs.Trip;

public class CreateTripDto
{
    [Required]
    public int RouteId { get; set; }

    [Required]
    public int BusId { get; set; }

    [Required]
    public DateTime DepartureTime { get; set; }

    [Required]
    public DateTime ArrivalTime { get; set; }

    [Range(1, 100000)]
    public decimal BasePrice { get; set; }
}

public class UpdateTripDto
{
    public DateTime? DepartureTime { get; set; }
    public DateTime? ArrivalTime { get; set; }

    [Range(1, 100000)]
    public decimal? BasePrice { get; set; }

    public string? Status { get; set; }
}

public class TripDto
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public int BusId { get; set; }
    public string BusNumber { get; set; } = string.Empty;
    public string BusType { get; set; } = string.Empty;
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public decimal BasePrice { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class SearchTripDto
{
    [Required]
    public string Origin { get; set; } = string.Empty;

    [Required]
    public string Destination { get; set; } = string.Empty;

    [Required]
    public DateTime Date { get; set; }
}
