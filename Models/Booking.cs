namespace BusTicketBooking.Models;

public enum BookingStatus { Pending, Confirmed, Cancelled, Completed }

public class Booking
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TripId { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public string ContactPhone { get; set; } = string.Empty;
    public string ContactEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Trip Trip { get; set; } = null!;
    public ICollection<BookingDetail> Details { get; set; } = new List<BookingDetail>();
}

public class BookingDetail
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int SeatId { get; set; }
    public string PassengerName { get; set; } = string.Empty;
    public string PassengerIdCard { get; set; } = string.Empty;
    public decimal SeatPrice { get; set; }

    public Booking Booking { get; set; } = null!;
    public Seat Seat { get; set; } = null!;
}
