# AcxiomCRM — assignment implementation draft
ASP.NET Core MVC (.NET 8), C#, Razor, Bootstrap, Chart.js, EF Core SQL Server and ASP.NET Core Identity. This source was generated without a .NET runtime; build and functional tests have NOT been executed. It is not a verified finished submission.

## Windows / PowerShell
1. Install .NET 8 SDK and ensure SQL Server is running. In appsettings.json adjust Server=localhost to your SQL Server instance if needed. Default uses Windows integrated authentication.
2. In the project directory run:
```powershell
dotnet --list-sdks
dotnet restore
dotnet build
$env:SeedAdminEmail = "admin@acxiom.local"
$env:SeedAdminPassword = Read-Host "Set a strong admin password"
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet dev-certs https --trust
dotnet run --urls "https://localhost:7043"
```
3. Open https://localhost:7043 after the terminal reports listening. Sign in with the seeded admin. Database is created on first start using EnsureCreated (development only). Register creates a SalesExecutive; admin can create users and assign managers.
4. Do not commit the password. Remove the environment variable after startup if not needed.

## API
Login through UI, then GET /api/auth/token for an antiforgery token. Send it as RequestVerificationToken header and retain session and antiforgery cookies for POST/PUT/DELETE. GET /api/customers, /api/leads, /api/opportunities, /api/followups, /api/reports/pipeline. Customer POST/PUT/DELETE and lead/opportunity POST are included. API responses use explicit response projections. No separate API token login.

## Acceptance checks (manual, not executed)
- Anonymous dashboard redirects to login; API returns 401.
- Register, sign in and logout; five failed attempts trigger lockout.
- Admin creates manager and executive; executive cannot see others' records; manager sees assigned team.
- Customer duplicate email/phone and invalid fields rejected; lead conversion requires qualified status.
- Opportunity rejects nonpositive amount, invalid probability and past active close date; planned follow-ups reject past dates.
- Create/update/delete records, check audit log, dashboard and all report pages.
- Check API response codes and CSRF protection; test tampered requests.

## Known limitations / remaining validation
No build or runtime tests executed; database creation, EF mappings, Razor compilation and security flows must be tested on a .NET/SQL Server machine. Shared CRM controller/views implement multiple modules instead of separate controllers per entity. HTML input validation plus server annotations are present, but full Razor unobtrusive business validation is incomplete. No automated tests, migrations, public deployment, API login/logout or follow-up POST, dedicated filter/sort/export controls, full account unlock UI, or production-ready security review. Some audit/security events and report details need further coverage; dashboard monthly sales uses expected close date, not an actual closing date. External CDN access needed for frontend assets. Do not claim production readiness or complete PDF acceptance until checked.
