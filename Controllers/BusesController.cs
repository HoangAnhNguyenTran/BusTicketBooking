using System.ComponentModel.DataAnnotations;
using BusTicketBooking.Data;
using BusTicketBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BusTicketBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class BusesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public BusesController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var buses = await _db.Buses
            .Include(b => b.Seats)
            .Select(b => new
            {
                b.Id,
                b.LicensePlate,
                b.BusNumber,
                BusType = b.BusType.ToString(),
                b.TotalSeats,
                b.IsActive,
                SeatCount = b.Seats.Count
            })
            .ToListAsync();

        return Ok(buses);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var bus = await _db.Buses
            .Include(b => b.Seats.OrderBy(s => s.RowNumber).ThenBy(s => s.SeatNumber))
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bus is null) return NotFound();

        return Ok(new
        {
            bus.Id,
            bus.LicensePlate,
            bus.BusNumber,
            BusType = bus.BusType.ToString(),
            bus.TotalSeats,
            bus.IsActive,
            Seats = bus.Seats.Select(s => new
            {
                s.Id,
                s.SeatNumber,
                SeatType = s.SeatType.ToString(),
                s.RowNumber
            })
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBusDto dto)
    {
        if (!Enum.TryParse<BusType>(dto.BusType, true, out var busType))
            return BadRequest(new { message = "Invalid bus type." });

        if (await _db.Buses.AnyAsync(b => b.LicensePlate == dto.LicensePlate))
            return Conflict(new { message = "License plate already exists." });

        var bus = new Bus
        {
            LicensePlate = dto.LicensePlate,
            BusNumber = dto.BusNumber,
            BusType = busType,
            TotalSeats = dto.TotalSeats,
            Seats = GenerateSeats(dto.TotalSeats)
        };

        _db.Buses.Add(bus);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = bus.Id },
            new { bus.Id, bus.LicensePlate, bus.BusNumber, bus.TotalSeats });
    }

    private static List<Seat> GenerateSeats(int totalSeats)
    {
        var seats = new List<Seat>();
        var seatTypes = new[] { SeatType.Window, SeatType.Aisle, SeatType.Middle, SeatType.Aisle, SeatType.Window };
        int seatsPerRow = 5;

        for (int i = 0; i < totalSeats; i++)
        {
            int row = i / seatsPerRow + 1;
            int col = i % seatsPerRow;
            char colChar = (char)('A' + col);
            seats.Add(new Seat
            {
                SeatNumber = $"{row}{colChar}",
                RowNumber = row,
                SeatType = col < seatTypes.Length ? seatTypes[col] : SeatType.Middle
            });
        }
        return seats;
    }
}

public class CreateBusDto
{
    [Required, MaxLength(20)]
    public string LicensePlate { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string BusNumber { get; set; } = string.Empty;

    [Required]
    public string BusType { get; set; } = string.Empty;

    [Range(10, 60)]
    public int TotalSeats { get; set; }
}
