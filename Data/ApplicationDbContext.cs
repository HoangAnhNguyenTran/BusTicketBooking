using BusTicketBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace BusTicketBooking.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<BusRoute> Routes { get; set; }
    public DbSet<Bus> Buses { get; set; }
    public DbSet<Seat> Seats { get; set; }
    public DbSet<Trip> Trips { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<BookingDetail> BookingDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Role).HasConversion<string>();
        });

        modelBuilder.Entity<Bus>(e =>
        {
            e.HasIndex(b => b.LicensePlate).IsUnique();
            e.Property(b => b.BusType).HasConversion<string>();
        });

        modelBuilder.Entity<Seat>(e =>
        {
            e.HasIndex(s => new { s.BusId, s.SeatNumber }).IsUnique();
            e.Property(s => s.SeatType).HasConversion<string>();
            e.HasOne(s => s.Bus)
             .WithMany(b => b.Seats)
             .HasForeignKey(s => s.BusId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Trip>(e =>
        {
            e.Property(t => t.BasePrice).HasPrecision(18, 2);
            e.Property(t => t.Status).HasConversion<string>();
            e.HasOne(t => t.Route)
             .WithMany(r => r.Trips)
             .HasForeignKey(t => t.RouteId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(t => t.Bus)
             .WithMany(b => b.Trips)
             .HasForeignKey(t => t.BusId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.HasIndex(b => b.BookingCode).IsUnique();
            e.Property(b => b.TotalAmount).HasPrecision(18, 2);
            e.Property(b => b.Status).HasConversion<string>();
            e.HasOne(b => b.User)
             .WithMany(u => u.Bookings)
             .HasForeignKey(b => b.UserId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(b => b.Trip)
             .WithMany(t => t.Bookings)
             .HasForeignKey(b => b.TripId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BookingDetail>(e =>
        {
            e.HasIndex(bd => new { bd.BookingId, bd.SeatId }).IsUnique();
            e.Property(bd => bd.SeatPrice).HasPrecision(18, 2);
            e.HasOne(bd => bd.Booking)
             .WithMany(b => b.Details)
             .HasForeignKey(bd => bd.BookingId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(bd => bd.Seat)
             .WithMany(s => s.BookingDetails)
             .HasForeignKey(bd => bd.SeatId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
