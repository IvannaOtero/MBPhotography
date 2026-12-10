# MBPhotography

MBPhotography is a photography website for a family-run business serving the Pacific Northwest. It brings the studio's work and story together with clear ways for clients to get in touch.

## Screenshots

| Home | Portfolio |
| --- | --- |
| ![MBPhotography home page](docs/screenshots/home.png) | ![MBPhotography portfolio gallery](docs/screenshots/portfolio.png) |

## Features

- A photo-led home page with a rotating hero carousel and featured session imagery.
- A portfolio gallery organized by session type, with full-screen photo viewing.
- About and contact pages featuring the family-run studio and its English- and Spanish-language service.
- A booking information page that directs clients to contact the studio to arrange a session.
- ASP.NET Core Identity sign-in and registration.
- SQLite-backed application data using Entity Framework Core.

## Run locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone https://github.com/IvannaOtero/MBPhotography.git
cd MBPhotography
dotnet run --project MBPhotography/MBPhotography.csproj
```

Open the local URL printed by ASP.NET Core. The included `http` launch profile uses `http://localhost:5003`. The application creates its SQLite database if it does not already exist.

## Tech stack

- ASP.NET Core MVC and Razor views
- Entity Framework Core with SQLite
- ASP.NET Core Identity
- Bootstrap and custom CSS/JavaScript

## Project layout

- `MBPhotography/Controllers` — MVC controllers and application endpoints
- `MBPhotography/Models` and `MBPhotography/Data` — domain models and database context
- `MBPhotography/Views` — Razor pages
- `MBPhotography/wwwroot` — styles, scripts, and photography assets

## Author

**Ivanna Otero**
