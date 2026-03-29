# Bus Ticket Booking API

A booking backend for bus routes and trips, with seat selection and booking lifecycle management.

## Tech Stack

- ASP.NET Core 8 Web API
- Entity Framework Core 8
- MySQL (Pomelo provider)
- JWT Bearer Authentication

## Core Features

- Authentication (`Customer` role by default)
- Route management
- Bus management with auto seat generation
- Trip scheduling and trip search
- Seat availability by trip
- Booking creation/cancellation
- Admin booking management

## Domain Model

- `User` (Admin/Customer)
- `BusRoute`
- `Bus` -> `Seat`
- `Trip` (Route + Bus)
- `Booking` -> `BookingDetail` (selected seats/passengers)

## Project Structure

- `Controllers/` endpoints
- `Data/` DbContext
- `Models/` entities and enums
- `DTOs/` contracts
- `Services/` auth service

## Prerequisites

- .NET SDK 8+
- MySQL Server 8+
- `dotnet-ef`

```bash
dotnet tool install --global dotnet-ef
```

## Configuration

Set in `appsettings.json`:

- `ConnectionStrings:DefaultConnection`
- `Jwt:Issuer`
- `Jwt:Audience`

Set secret key locally:

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<your-strong-secret>"
```

## Database Setup

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

> Auto-migration is enabled at startup.

## Run

```bash
dotnet run --urls http://localhost:5003
```

## Authentication

- Register: `POST /api/auth/register`
- Login: `POST /api/auth/login`

Use token header:

```http
Authorization: Bearer <token>
```

## Main API Endpoints

### Routes

- `GET /api/routes`
- `GET /api/routes/{id}`
- `POST /api/routes` (Admin)
- `PUT /api/routes/{id}` (Admin)

### Buses

- `GET /api/buses` (Admin)
- `GET /api/buses/{id}` (Admin)
- `POST /api/buses` (Admin)

### Trips

- `GET /api/trips/search`
- `GET /api/trips/{id}`
- `GET /api/trips/{id}/seats`
- `POST /api/trips` (Admin)

### Bookings

- `GET /api/bookings/my`
- `GET /api/bookings/my/{id}`
- `POST /api/bookings`
- `DELETE /api/bookings/my/{id}/cancel`
- `GET /api/bookings` (Admin)

## Typical Local Flow

1. Create a bus (seats are auto-generated).
2. Create a route.
3. Create a trip for route + bus.
4. Search trip and check seat availability.
5. Create booking with passenger + seat selection.

## Notes

- Seat conflict is validated at booking time.
- New users are `Customer`; create/update an admin user in DB for admin APIs.
