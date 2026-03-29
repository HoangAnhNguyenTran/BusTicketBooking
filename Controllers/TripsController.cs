using BusTicketBooking.Data;
using BusTicketBooking.DTOs.Seat;
using BusTicketBooking.DTOs.Trip;
using BusTicketBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BusTicketBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public TripsController(ApplicationDbContext db) => _db = db;

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] SearchTripDto dto)
    {
        var date = dto.Date.Date;

        var trips = await _db.Trips
            .Include(t => t.Route)
            .Include(t => t.Bus).ThenInclude(b => b.Seats)
            .Include(t => t.Bookings).ThenInclude(b => b.Details)
            .Where(t =>
                t.Status == TripStatus.Scheduled &&
                t.Route.Origin.Contains(dto.Origin) &&
                t.Route.Destination.Contains(dto.Destination) &&
                t.DepartureTime.Date == date)
            .ToListAsync();

        var result = trips.Select(t =>
        {
            var bookedSeatIds = t.Bookings
                .Where(b => b.Status != BookingStatus.Cancelled)
                .SelectMany(b => b.Details)
                .Select(d => d.SeatId)
                .ToHashSet();

            return new TripDto
            {
                Id = t.Id,
                RouteId = t.RouteId,
                Origin = t.Route.Origin,
                Destination = t.Route.Destination,
                BusId = t.BusId,
                BusNumber = t.Bus.BusNumber,
                BusType = t.Bus.BusType.ToString(),
                TotalSeats = t.Bus.TotalSeats,
                AvailableSeats = t.Bus.Seats.Count - bookedSeatIds.Count,
                DepartureTime = t.DepartureTime,
                ArrivalTime = t.ArrivalTime,
                BasePrice = t.BasePrice,
                Status = t.Status.ToString()
            };
        });

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var t = await _db.Trips
            .Include(t => t.Route)
            .Include(t => t.Bus).ThenInclude(b => b.Seats)
            .Include(t => t.Bookings).ThenInclude(b => b.Details)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (t is null) return NotFound();

        var bookedSeatIds = t.Bookings
            .Where(b => b.Status != BookingStatus.Cancelled)
            .SelectMany(b => b.Details)
            .Select(d => d.SeatId)
            .ToHashSet();

        return Ok(new TripDto
        {
            Id = t.Id,
            RouteId = t.RouteId,
            Origin = t.Route.Origin,
            Destination = t.Route.Destination,
            BusId = t.BusId,
            BusNumber = t.Bus.BusNumber,
            BusType = t.Bus.BusType.ToString(),
            TotalSeats = t.Bus.TotalSeats,
            AvailableSeats = t.Bus.Seats.Count - bookedSeatIds.Count,
            DepartureTime = t.DepartureTime,
            ArrivalTime = t.ArrivalTime,
            BasePrice = t.BasePrice,
            Status = t.Status.ToString()
        });
    }

    [HttpGet("{id}/seats")]
    public async Task<IActionResult> GetSeatAvailability(int id)
    {
        var trip = await _db.Trips
            .Include(t => t.Bus).ThenInclude(b => b.Seats)
            .Include(t => t.Bookings).ThenInclude(b => b.Details)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trip is null) return NotFound();

        var bookedSeatIds = trip.Bookings
            .Where(b => b.Status != BookingStatus.Cancelled)
            .SelectMany(b => b.Details)
            .Select(d => d.SeatId)
            .ToHashSet();

        var seats = trip.Bus.Seats
            .OrderBy(s => s.RowNumber).ThenBy(s => s.SeatNumber)
            .Select(s => new SeatAvailabilityDto
            {
                Id = s.Id,
                SeatNumber = s.SeatNumber,
                SeatType = s.SeatType.ToString(),
                RowNumber = s.RowNumber,
                IsAvailable = !bookedSeatIds.Contains(s.Id)
            });

        return Ok(seats);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateTripDto dto)
    {
        if (!await _db.Routes.AnyAsync(r => r.Id == dto.RouteId && r.IsActive))
            return BadRequest(new { message = "Route not found or inactive." });
        if (!await _db.Buses.AnyAsync(b => b.Id == dto.BusId && b.IsActive))
            return BadRequest(new { message = "Bus not found or inactive." });
        if (dto.ArrivalTime <= dto.DepartureTime)
            return BadRequest(new { message = "Arrival must be after departure." });

        var trip = new Trip
        {
            RouteId = dto.RouteId,
            BusId = dto.BusId,
            DepartureTime = dto.DepartureTime,
            ArrivalTime = dto.ArrivalTime,
            BasePrice = dto.BasePrice
        };

        _db.Trips.Add(trip);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = trip.Id },
            new { trip.Id, trip.DepartureTime, trip.BasePrice });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTripDto dto)
    {
        var trip = await _db.Trips.FindAsync(id);
        if (trip is null) return NotFound();

        if (dto.DepartureTime.HasValue) trip.DepartureTime = dto.DepartureTime.Value;
        if (dto.ArrivalTime.HasValue) trip.ArrivalTime = dto.ArrivalTime.Value;
        if (dto.BasePrice.HasValue) trip.BasePrice = dto.BasePrice.Value;
        if (dto.Status is not null &&
            Enum.TryParse<TripStatus>(dto.Status, true, out var status))
            trip.Status = status;

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
