namespace BusTicketBooking.Models;

public enum BusType { Standard, Express, Sleeper, VIP }

public class Bus
{
    public int Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string BusNumber { get; set; } = string.Empty;
    public BusType BusType { get; set; }
    public int TotalSeats { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    public ICollection<Trip> Trips { get; set; } = new List<Trip>();
}
