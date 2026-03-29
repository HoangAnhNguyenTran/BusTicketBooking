namespace BusTicketBooking.DTOs.Seat;

public class SeatAvailabilityDto
{
    public int Id { get; set; }
    public string SeatNumber { get; set; } = string.Empty;
    public string SeatType { get; set; } = string.Empty;
    public int RowNumber { get; set; }
    public bool IsAvailable { get; set; }
}
