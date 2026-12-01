# CafeQuick — DeAnthony Patterson contribution draft
CWEB2302, Excelsior Community College. Data layer, order service, request timing and service tests only. Read-only demonstration views are scaffolding, not Antonio's final UI. Identity database schema is included; authentication, roles and API are Orville's responsibility.

## Setup in Visual Studio 2022
Install ASP.NET and web development workload, .NET 8 SDK and SQL Server LocalDB. Open CafeQuick.sln, restore NuGet packages, set CafeQuick as startup project. In Package Manager Console select CafeQuick as default project.

## Required two migrations (not generated here)
The SDK was unavailable in the authoring environment. Generate actual migrations locally: temporarily remove `.HasIndex(x=>x.Name).IsUnique();` (remove the entire corresponding statement) from ApplicationDbContext.OnModelCreating. Run `Add-Migration InitialCreate`. Restore that statement and run `Add-Migration UniqueMenuName`, then `Update-Database`. This is a genuine model change and creates the unique index in migration two. Commit both generated migrations and snapshot. Do not use EnsureCreated. Run F5 and browse /Demo, /Demo/Lazy and /Demo/Compare/2. Search Jerk; inspect category names and console timing logs.

## Tests
Run Test > Run All Tests or `dotnet test`. Four service tests are supplied, not executed here. InMemory does not enforce SQL constraints; manually verify duplicate index on LocalDB. Team still needs controller and integration tests.

## Integration
Keep one ApplicationDbContext and migration owner. Orville should configure Identity using IdentityUser (or coordinate a model change), authentication and authorization middleware before routes. Pass authenticated user ID from claims to IOrderService, never from client input. Antonio should use MenuService.SearchAsync for eager loading and LazyAsync for lazy loading while request scope is alive. Validate ModelState before calling AddAsync, display its returned error; API should map duplicate to 409 (prefer a typed result when integrating). Inject IOrderService into the real order controller; demo controller only proves DI resolution. Implement staff status changes and menu editing in team controllers. Remove demo routes when integrating or protect them under team policies. Scoped services share the request-scoped DbContext; singleton TimeProvider is stateless. Dates stored as UTC; convert Jamaica pickup input to offset -05:00 before service calls. Cancellation currently has no concurrency token; coordinate concurrency protection before production use.

## Video talking points (about 2 minutes)
Show Category, MenuItem and Order foreign keys, annotations, unique index and the two generated migrations. Explain seed data and show menu search. Compare parameterized FromSql with LINQ. Show Include versus virtual navigation lazy loading. Explain OrderService validation, ownership check and scoped registration. Show timing middleware and console output. Run tests on screen and report actual results only.

## Rubric status
A: models, seed, LINQ, SQL, logging and loading code supplied; migrations must be generated and verified. Duplicate message UI and API integration remain. E: middleware and service supplied; real controller integration and custom filter remain. F: four service tests supplied; run locally, controller/integration tests and deployment remain. G/H: merge documentation, make genuine commits and record own explanation. No fabricated commit history or test results. This is a starting implementation to review, understand and adapt, not a verified submission.
