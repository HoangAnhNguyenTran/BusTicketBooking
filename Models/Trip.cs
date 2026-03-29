namespace BusTicketBooking.Models;

public enum TripStatus { Scheduled, InProgress, Completed, Cancelled }

public class Trip
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public int BusId { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public decimal BasePrice { get; set; }
    public TripStatus Status { get; set; } = TripStatus.Scheduled;

    public BusRoute Route { get; set; } = null!;
    public Bus Bus { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
