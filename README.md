# DriveNow

**DriveNow** is a simple, minimalist car rental management system built with **Blazor Web App (.NET 10)** and Bootstrap.
Staff users can sign in, manage cars and bookings, and view rental locations.

> Module: Full Stack Development 1 – Final Project (CA3)

## Features

- **Authentication** – login / logout, protected pages, session kept in session storage (custom `AuthenticationStateProvider`, hardcoded users)
- **Role-based UI** – only the `Admin` role can delete cars
- **Dashboard** – total cars, available cars, active bookings, total locations, and cars out on rental today
- **Cars** – list, add, edit, delete, search and "available only" filter, with all business rules (unique registration, length and range validation, no delete with active bookings)
- **Bookings** – list, create, delete, overlap detection (client check + API `409 Conflict` handling), automatic availability display, estimated cost
- **Locations** – read-only list, search and details view
- **Error handling** – loading indicators, empty states, friendly messages and graceful behaviour when an API fails
- **Reusable components** – `DashboardCard`, `SearchBox`, `ConfirmDeleteModal`, `AppAlert`, `Modal`, `LoadingSpinner`, `EmptyState`, `CarForm`, `BookingForm`, `NavMenu`

## Tech

- Blazor Web App (.NET 10), Interactive Server render mode
- Bootstrap 5 (CDN) + a small custom stylesheet (`wwwroot/app.css`)
- REST APIs: `https://egolance.com/api/cars`, `/bookings`, `/locations`

## Project structure

```
Components/
  Layout/    MainLayout, LoginLayout, NavMenu, RedirectToLogin
  Pages/     Login, Dashboard, Cars, Bookings, Locations
  Shared/    reusable components
Models/      Car, Booking, Location, LoginModel, UserSession, ApiResult
Services/    CarService, BookingService, LocationService, AuthService,
             CustomAuthStateProvider, AppState, ApiServiceBase
```

## Setup

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download).
2. Clone the repository and open the folder.
3. Run:

   ```bash
   dotnet run
   ```

4. Open the URL shown in the terminal (by default `http://localhost:5080`).

The API base URL can be changed in `appsettings.json` (`ApiSettings:BaseUrl`).

### Demo accounts

| Username | Password   | Role  |
| -------- | ---------- | ----- |
| admin    | admin123   | Admin |
| staff    | staff123   | Staff |

## Screenshots

<img width="1920" height="921" alt="imagen" src="https://github.com/user-attachments/assets/9a511c77-6ed1-457b-b564-188ad4f821b5" />
<img width="1920" height="921" alt="imagen" src="https://github.com/user-attachments/assets/389c9a19-153d-4cc7-b3a0-0c4094a0ea71" />
<img width="1920" height="920" alt="imagen" src="https://github.com/user-attachments/assets/0e1d38b9-2971-4fbb-9f73-b2f30cc688bf" />
<img width="1920" height="922" alt="imagen" src="https://github.com/user-attachments/assets/a8c423b9-8fa8-4271-8567-93782407d939" />
<img width="1920" height="923" alt="imagen" src="https://github.com/user-attachments/assets/05e49cbe-3734-4404-bc99-e95834711c42" />



## Author

_Guillem Fernández Benet – 84192 – Dorset College_
