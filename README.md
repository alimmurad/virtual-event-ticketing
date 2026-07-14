# 🎟️ Virtual Event Ticketing

A full-featured event ticketing web application built with **ASP.NET Core MVC** and **PostgreSQL**. Users browse and purchase tickets for virtual events; organizers manage events, categories, and sales analytics from a dashboard.

> Built as a team project (2 developers) for COMP2139 — Web Application Development at George Brown College.

## Features

- **User accounts & roles** — registration, login, and role-based access with ASP.NET Core Identity
- **Event management** — create, edit, and categorize events with full CRUD
- **Ticket purchasing** — purchase flow with per-user purchase history
- **Organizer dashboard** — manage events and view sales analytics
- **Server-side validation** and custom error handling throughout

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core MVC (.NET 9) |
| ORM | Entity Framework Core + Npgsql |
| Database | PostgreSQL |
| Auth | ASP.NET Core Identity |
| Frontend | Razor Views, Bootstrap, JavaScript |

## Running Locally

**Prerequisites:** .NET 9 SDK and PostgreSQL 14+.

1. Create a PostgreSQL database named `VirtualEventTicketing`.
2. In `appsettings.json`, set your own database password in `DefaultConnection` (the committed value is a placeholder).
3. Apply migrations and run:

```bash
dotnet ef database update
dotnet run
```

The app starts on `https://localhost:5001`.

## Project Structure

```
Controllers/    MVC controllers (Events, Purchases, Dashboard, Analytics…)
Models/         Domain models & Identity user
ViewModels/     View-specific models
Data/           DbContext & seeding
Migrations/     EF Core migrations
Views/          Razor views
wwwroot/        Static assets
```
