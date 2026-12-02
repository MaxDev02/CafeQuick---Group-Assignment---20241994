# CafeQuick

**Excelsior Community College | CWEB2302 – Web Development II | Semester 1, 2026/27**

CafeQuick is an ASP.NET Core MVC cafeteria pre-ordering application designed to reduce queues at Excelsior Community College. Students can browse meals by name or category, place orders for future pickup times and manage their own pending orders. Kitchen staff manage menu items and order status, while administrators have additional record-management privileges. A JSON API provides token-authenticated access to cafeteria records.

## Technology

- C#, ASP.NET Core MVC and Razor views (.NET 8)
- Entity Framework Core, SQL Server / LocalDB and ASP.NET Core Identity
- JWT bearer authentication, role-based authorization and named policies
- Bootstrap, jQuery and client/server validation
- xUnit, ASP.NET Core integration testing and IIS publishing

## Data model

| Record | Purpose and relationships |
| --- | --- |
| Category | Groups menu items; one category has many menu items. |
| MenuItem | Stores a unique name, price, availability and category; one item can have many orders. |
| Order | Stores quantity, pickup time, placed date and status; belongs to a menu item and student account. |

## Getting started

### Prerequisites

Install Visual Studio 2022 with the ASP.NET and web development workload, the .NET 8 SDK, and SQL Server LocalDB or SQL Server Express. Restore NuGet dependencies from the project files. The supplied contributions use different EF Core 8.0 patch versions; align EF Core runtime, SQL Server, Design, Tools, Proxies and InMemory packages and compatible Identity dependencies in the merged solution before building.

### Run the integrated application

1. Clone the team's public GitHub repository and open `CafeQuick.sln` in Visual Studio. Alternatively, open `CafeQuick/CafeQuick.csproj` to run the web project directly.
2. Set `CafeQuick` as the startup project. Restore NuGet packages and build the solution.
3. Configure `ConnectionStrings:DefaultConnection` in `appsettings.json` for your SQL Server instance. Example LocalDB configuration:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CafeQuick;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

   Preserve the Identity and JWT settings from Orville's implementation. Use a development-only JWT key locally and a securely configured secret for deployment. Do not publish real credentials.
4. Open **Tools > NuGet Package Manager > Package Manager Console**, select `CafeQuick` as the default project, and run:

   ```powershell
   Update-Database
   ```

   DeAnthony owns migrations. His archive contains `InitialCreate` and `UniqueMenuName`. Orville's archive has a separate Identity/model migration history; reconcile the context, Identity user type and migration snapshot before applying migrations to a fresh database. Do not blindly combine both migration histories or use `EnsureCreated` with SQL Server migrations.
5. Press F5 or run:

   ```powershell
   dotnet run --project CafeQuick/CafeQuick.csproj
   ```

6. Open the URL shown in the console or Visual Studio. Register or sign in through the Identity pages.

## Test accounts and roles

These are coursework-only credentials from Orville's configuration, seeder and HTTP request file.

| Role | Email | Test password |
| --- | --- | --- |
| Student | `student1@cafequick.com` | `CafeQuick123!` |
| KitchenStaff | `kitchen@cafequick.com` | `Kitchen123!` |
| Admin | `admin@cafequick.com` | `Admin123!` |

The admin and kitchen accounts are seeded at startup. Register the student account through Identity if it does not already exist. The Identity role identifier is `KitchenStaff` (no space).

- **Student:** browse the menu, place orders, view their own orders and cancel their own pending orders.
- **KitchenStaff:** manage categories and menu items, view incoming orders and update order status.
- **Admin:** administrative access, including protected category and menu deletion. The plan also calls for role assignment; a dedicated role-management UI is not verified.

The current API policies require the exact roles listed below; Admin does not automatically inherit KitchenStaff or Student permissions.

## API endpoints

Use `CafeQuick/CafeQuick.http` in Visual Studio to execute the labelled requests. Set `@host` to the running application URL (the supplied file uses `https://localhost:7272`). Login first and send the returned token as `Authorization: Bearer <token>` on protected requests.

| Method | Endpoint | Access | Success |
| --- | --- | --- | --- |
| POST | `/api/auth/login` | Anonymous | 200 |
| GET | `/api/auth/test-secure` | Authenticated JWT | 200 |
| GET | `/api/auth/test-kitchen` | KitchenStaff | 200 |
| GET | `/api/categories` | Anonymous | 200 |
| GET | `/api/categories/{id}` | Anonymous | 200 |
| POST | `/api/categories` | KitchenStaff | 201 |
| PUT | `/api/categories/{id}` | KitchenStaff | 204 |
| DELETE | `/api/categories/{id}` | Admin | 204 |
| GET | `/api/menu-items` | Anonymous | 200 |
| GET | `/api/menu-items/{id}` | Anonymous | 200 |
| POST | `/api/menu-items` | KitchenStaff | 201 |
| PUT | `/api/menu-items/{id}` | KitchenStaff | 204 |
| DELETE | `/api/menu-items/{id}` | Admin | 204 |
| GET | `/api/orders` | Authenticated JWT; students see their own | 200 |
| GET | `/api/orders/{id}` | Owner or authorized staff/admin | 200 |
| POST | `/api/orders` | Student | 201 |
| PUT | `/api/orders/{id}/status` | KitchenStaff | 204 |
| DELETE | `/api/orders/{id}` | Student; own pending order | 204 |

The API uses DTOs and returns 400 for invalid requests, 401 for missing/invalid authentication, 403 for forbidden access, 404 for missing records and 409 for applicable conflicts. Created records return 201 with a Location header. Verify these responses against the merged running application.

## Request pipeline and service lifetimes

- `RequestTimingMiddleware` records request duration for diagnostics.
- `ActionAuditFilter` logs MVC action execution and is registered through MVC filters.
- `IOrderService` / `OrderService` and `MenuService` are scoped so each request shares its request-scoped EF Core context. Antonio's `MenuQueries` and `ActionAuditFilter` are also scoped. Orville's `JwtTokenService` is scoped.
- `TimeProvider.System` is registered as a singleton in DeAnthony's contribution because the system clock provider is shared and does not hold request-specific database state.

## Testing

Open the solution and select **Test > Run All Tests**, or run from the solution directory:

```powershell
dotnet restore
dotnet build CafeQuick.sln
dotnet test CafeQuick.sln
```

DeAnthony supplies order service unit tests, Antonio supplies menu controller and validation tests, and Orville supplies API integration tests and order-related tests. Reconcile overlapping test files and project references during integration. Verify invalid input, missing IDs, past pickup times, ownership restrictions, duplicate menu names and JWT 401/403 responses. In-memory tests do not verify SQL Server unique indexes; test those against SQL Server as well.

## Deployment (IIS)

**Target:** Windows IIS. Antonio's archive includes `Properties/PublishProfiles/IISFolder.pubxml`. A working deployment URL was not supplied and deployment has not been independently verified.

1. Enable IIS and install the ASP.NET Core .NET 8 Hosting Bundle.
2. Publish the integrated web project in Release mode using Visual Studio's folder publish option or:

   ```powershell
   dotnet publish CafeQuick/CafeQuick.csproj -c Release -o ./publish
   ```
3. Create an IIS site pointing to the published folder and set its application pool to **No Managed Code**. Grant the pool identity appropriate folder and database access.
4. Configure the production connection string and JWT secret securely. Prefer SQL Server Express; LocalDB requires the application pool to run under the Windows user who owns the LocalDB instance.
5. Apply the reconciled migrations, browse the IIS site and verify login, menu management and API requests.

Record the actual IIS URL here once deployment succeeds and show the running site in the group video.

## Team contributions

| Member | Objectives | Contribution |
| --- | --- | --- |
| DeAnthony Patterson | A, E/F shared | EF Core entities and relationships, SQL Server, annotations, unique index, migrations and seed data, LINQ search/sort, eager/lazy loading, raw SQL comparison, database logging, request timing middleware, scoped order service and service unit tests. Migration owner. |
| Orville Baker | C, D, F shared | Identity registration/login/logout, roles, policies, fallback authorization, My Orders, JWT login, attribute-routed API controllers and DTOs, HTTP request collection and integration tests. |
| Antonio Gray | B, E/F shared | Conventional MVC routing with integer constraint and custom default, menu CRUD, category add/edit, shared layout, partials, view component, model/ViewBag/TempData, linked dropdowns, helpers, custom client/server validation, action filter, controller tests and IIS publishing preparation. |
| All members | G, H1, H2 | Public repository, individual commits on at least three different days, README, revised plan and 6–10 minute demonstration video. |



