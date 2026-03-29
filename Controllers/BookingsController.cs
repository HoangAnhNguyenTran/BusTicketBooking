using System.Security.Claims;
using System.Data;
using BusTicketBooking.Data;
using BusTicketBooking.DTOs.Booking;
using BusTicketBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BusTicketBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public BookingsController(ApplicationDbContext db) => _db = db;

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = GetUserId();
        var bookings = await _db.Bookings
            .Include(b => b.Trip).ThenInclude(t => t.Route)
            .Include(b => b.Trip).ThenInclude(t => t.Bus)
            .Include(b => b.Details).ThenInclude(d => d.Seat)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => MapToBookingDto(b))
            .ToListAsync();

        return Ok(bookings);
    }

    [HttpGet("my/{id}")]
    public async Task<IActionResult> GetMyBookingById(int id)
    {
        var userId = GetUserId();
        var booking = await _db.Bookings
            .Include(b => b.Trip).ThenInclude(t => t.Route)
            .Include(b => b.Trip).ThenInclude(t => t.Bus)
            .Include(b => b.Details).ThenInclude(d => d.Seat)
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

        return booking is null ? NotFound() : Ok(MapToBookingDto(booking));
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
    {
        var userId = GetUserId();

        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var trip = await _db.Trips
            .Include(t => t.Bus).ThenInclude(b => b.Seats)
            .FirstOrDefaultAsync(t => t.Id == dto.TripId);

        if (trip is null || trip.Status != TripStatus.Scheduled)
            return BadRequest(new { message = "Trip not available." });

        var requestedSeatIds = dto.Passengers.Select(p => p.SeatId).ToList();

        if (!requestedSeatIds.Any())
            return BadRequest(new { message = "At least one seat must be selected." });

        if (requestedSeatIds.Distinct().Count() != requestedSeatIds.Count)
            return BadRequest(new { message = "Duplicate seat selection." });

        foreach (var seatId in requestedSeatIds)
        {
            if (!trip.Bus.Seats.Any(s => s.Id == seatId))
                return BadRequest(new { message = $"Seat {seatId} does not belong to this bus." });
        }

        // Re-check seat conflicts from database inside a serializable transaction.
        var conflictedSeatIds = await _db.BookingDetails
            .Where(d => requestedSeatIds.Contains(d.SeatId))
            .Where(d => d.Booking.TripId == dto.TripId)
            .Where(d => d.Booking.Status != BookingStatus.Cancelled)
            .Select(d => d.SeatId)
            .Distinct()
            .ToListAsync();

        if (conflictedSeatIds.Any())
        {
            var conflictedSeatNumbers = trip.Bus.Seats
                .Where(s => conflictedSeatIds.Contains(s.Id))
                .Select(s => s.SeatNumber)
                .OrderBy(s => s)
                .ToList();

            return Conflict(new
            {
                message = $"Seat already booked: {string.Join(", ", conflictedSeatNumbers)}"
            });
        }

        var bookingCode = $"BUS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper()}";

        var booking = new Booking
        {
            UserId = userId,
            TripId = dto.TripId,
            BookingCode = bookingCode,
            ContactPhone = dto.ContactPhone,
            ContactEmail = dto.ContactEmail,
            Status = BookingStatus.Confirmed,
            Details = dto.Passengers.Select(p => new BookingDetail
            {
                SeatId = p.SeatId,
                PassengerName = p.PassengerName,
                PassengerIdCard = p.PassengerIdCard,
                SeatPrice = trip.BasePrice
            }).ToList()
        };
        booking.TotalAmount = booking.Details.Count * trip.BasePrice;

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return CreatedAtAction(nameof(GetMyBookingById), new { id = booking.Id },
            new { message = "Booking confirmed.", bookingId = booking.Id, bookingCode });
    }

    [HttpDelete("my/{id}/cancel")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var userId = GetUserId();
        var booking = await _db.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

        if (booking is null) return NotFound();
        if (booking.Status == BookingStatus.Cancelled)
            return BadRequest(new { message = "Booking already cancelled." });
        if (booking.Status == BookingStatus.Completed)
            return BadRequest(new { message = "Completed bookings cannot be cancelled." });

        booking.Status = BookingStatus.Cancelled;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? tripId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = _db.Bookings
            .Include(b => b.User)
            .Include(b => b.Trip).ThenInclude(t => t.Route)
            .Include(b => b.Trip).ThenInclude(t => t.Bus)
            .Include(b => b.Details).ThenInclude(d => d.Seat)
            .AsQueryable();

        if (tripId.HasValue)
            query = query.Where(b => b.TripId == tripId.Value);

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<BookingStatus>(status, true, out var parsedStatus))
            query = query.Where(b => b.Status == parsedStatus);

        var total = await query.CountAsync();
        var bookings = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new AdminBookingDto
            {
                Id = b.Id,
                BookingCode = b.BookingCode,
                Status = b.Status.ToString(),
                UserId = b.UserId,
                CustomerName = b.User.FullName,
                CustomerEmail = b.User.Email,
                TripId = b.TripId,
                Origin = b.Trip.Route.Origin,
                Destination = b.Trip.Route.Destination,
                DepartureTime = b.Trip.DepartureTime,
                ArrivalTime = b.Trip.ArrivalTime,
                BusNumber = b.Trip.Bus.BusNumber,
                ContactPhone = b.ContactPhone,
                ContactEmail = b.ContactEmail,
                TotalAmount = b.TotalAmount,
                CreatedAt = b.CreatedAt,
                Details = b.Details.Select(d => new BookingDetailDto
                {
                    SeatId = d.SeatId,
                    SeatNumber = d.Seat.SeatNumber,
                    SeatType = d.Seat.SeatType.ToString(),
                    PassengerName = d.PassengerName,
                    PassengerIdCard = d.PassengerIdCard,
                    SeatPrice = d.SeatPrice
                }).ToList()
            })
            .ToListAsync();

        return Ok(new { total, page, pageSize, data = bookings });
    }

    private static BookingDto MapToBookingDto(Booking b) => new()
    {
        Id = b.Id,
        BookingCode = b.BookingCode,
        Status = b.Status.ToString(),
        TripId = b.TripId,
        Origin = b.Trip.Route.Origin,
        Destination = b.Trip.Route.Destination,
        DepartureTime = b.Trip.DepartureTime,
        ArrivalTime = b.Trip.ArrivalTime,
        BusNumber = b.Trip.Bus.BusNumber,
        ContactPhone = b.ContactPhone,
        ContactEmail = b.ContactEmail,
        TotalAmount = b.TotalAmount,
        CreatedAt = b.CreatedAt,
        Details = b.Details.Select(d => new BookingDetailDto
        {
            SeatId = d.SeatId,
            SeatNumber = d.Seat.SeatNumber,
            SeatType = d.Seat.SeatType.ToString(),
            PassengerName = d.PassengerName,
            PassengerIdCard = d.PassengerIdCard,
            SeatPrice = d.SeatPrice
        }).ToList()
    };
}
