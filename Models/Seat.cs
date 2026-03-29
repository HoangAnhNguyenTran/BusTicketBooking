namespace BusTicketBooking.Models;

public enum SeatType { Window, Aisle, Middle }

public class Seat
{
    public int Id { get; set; }
    public int BusId { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public SeatType SeatType { get; set; }
    public int RowNumber { get; set; }

    public Bus Bus { get; set; } = null!;
    public ICollection<BookingDetail> BookingDetails { get; set; } = new List<BookingDetail>();
}
