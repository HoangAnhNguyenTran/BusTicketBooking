using BusTicketBooking.Data;
using BusTicketBooking.DTOs.Route;
using BusTicketBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BusTicketBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoutesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public RoutesController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? origin, [FromQuery] string? destination)
    {
        var query = _db.Routes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(origin))
            query = query.Where(r => r.Origin.Contains(origin));
        if (!string.IsNullOrWhiteSpace(destination))
            query = query.Where(r => r.Destination.Contains(destination));

        var routes = await query
            .Where(r => r.IsActive)
            .Select(r => new RouteDto
            {
                Id = r.Id,
                Origin = r.Origin,
                Destination = r.Destination,
                DistanceKm = r.DistanceKm,
                EstimatedDurationMinutes = r.EstimatedDurationMinutes,
                IsActive = r.IsActive,
                TripCount = r.Trips.Count(t => t.Status == TripStatus.Scheduled)
            })
            .ToListAsync();

        return Ok(routes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var route = await _db.Routes
            .Where(r => r.Id == id)
            .Select(r => new RouteDto
            {
                Id = r.Id,
                Origin = r.Origin,
                Destination = r.Destination,
                DistanceKm = r.DistanceKm,
                EstimatedDurationMinutes = r.EstimatedDurationMinutes,
                IsActive = r.IsActive,
                TripCount = r.Trips.Count(t => t.Status == TripStatus.Scheduled)
            })
            .FirstOrDefaultAsync();

        return route is null ? NotFound() : Ok(route);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateRouteDto dto)
    {
        var route = new BusRoute
        {
            Origin = dto.Origin,
            Destination = dto.Destination,
            DistanceKm = dto.DistanceKm,
            EstimatedDurationMinutes = dto.EstimatedDurationMinutes
        };

        _db.Routes.Add(route);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = route.Id },
            new { route.Id, route.Origin, route.Destination });
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRouteDto dto)
    {
        var route = await _db.Routes.FindAsync(id);
        if (route is null) return NotFound();

        if (dto.Origin is not null) route.Origin = dto.Origin;
        if (dto.Destination is not null) route.Destination = dto.Destination;
        if (dto.DistanceKm.HasValue) route.DistanceKm = dto.DistanceKm.Value;
        if (dto.EstimatedDurationMinutes.HasValue) route.EstimatedDurationMinutes = dto.EstimatedDurationMinutes.Value;
        if (dto.IsActive.HasValue) route.IsActive = dto.IsActive.Value;

        await _db.SaveChangesAsync();
        return NoContent();
    }
}
