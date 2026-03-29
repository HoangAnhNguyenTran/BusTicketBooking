using System.ComponentModel.DataAnnotations;

namespace BusTicketBooking.DTOs.Booking;

public class PassengerDto
{
    [Required, MaxLength(100)]
    public string PassengerName { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string PassengerIdCard { get; set; } = string.Empty;

    [Required]
    public int SeatId { get; set; }
}

public class CreateBookingDto
{
    [Required]
    public int TripId { get; set; }

    [Required, Phone]
    public string ContactPhone { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string ContactEmail { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public List<PassengerDto> Passengers { get; set; } = new();
}

public class BookingDetailDto
{
    public int SeatId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string SeatType { get; set; } = string.Empty;
    public string PassengerName { get; set; } = string.Empty;
    public string PassengerIdCard { get; set; } = string.Empty;
    public decimal SeatPrice { get; set; }
}

public class BookingDto
{
    public int Id { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int TripId { get; set; }
    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public string BusNumber { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<BookingDetailDto> Details { get; set; } = new();
}

public class AdminBookingDto : BookingDto
{
    public int UserId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
}
