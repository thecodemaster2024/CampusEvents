# Campus Events Management System (CEMS)

CEMS is a server-rendered ASP.NET Core MVC/Razor application using ASP.NET Core
Identity, EF Core, SQL Server, project-owned CSS, and xUnit integration tests.

## Repository layout

- `CampusEvents.slnx` — solution
- `src/CampusEvents/` — MVC application
- `tests/CampusEvents.Tests/` — SQL Server-backed relational and HTTP tests
- `docs/Project1-Traceability.md` — independent SRS acceptance statuses and evidence
- `docs/Dependency-Audit.md` — resolved package graph and vulnerability review
- `docs/Production-Readiness.md` — operational controls, decisions, and blockers
- `docs/Operations-SOP.md` — release and deployment procedure
- `docs/Recovery-and-Incident-Response.md` — outage, restore, and incident procedures

## Prerequisites

- .NET SDK 11.0.x (`net11.0`)
- SQL Server LocalDB for the default integration-test database
- SQL Server or LocalDB for local application development
- The repository-pinned EF Core CLI tool (`dotnet tool restore`)

The application and EF Core SQL Server packages are version 11.0.1. Check the
installed SDK, runtime, and EF CLI with `dotnet --info` and `dotnet ef --version`.

## Development configuration

The application reads `ConnectionStrings:DefaultConnection`. Set it through
Development user secrets rather than committing a connection string:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDev;Integrated Security=True;TrustServerCertificate=True" --project .\src\CampusEvents\CampusEvents.csproj
```

For the Development-only Organizer and Administrator seed accounts, configure
`SeedAccounts:Organizer:Email`, `SeedAccounts:Organizer:Password`,
`SeedAccounts:Administrator:Email`, and `SeedAccounts:Administrator:Password`
with `dotnet user-secrets set`. Use disposable local credentials that satisfy
the Identity password policy. Seeding runs only in Development; do not deploy
these seed values or use them as production credentials.

Apply and inspect migrations against the configured local database:

```powershell
dotnet tool restore
dotnet ef migrations list --project .\src\CampusEvents\CampusEvents.csproj
dotnet ef database update --project .\src\CampusEvents\CampusEvents.csproj
```

Run the application from the solution root:

```powershell
dotnet run --project .\src\CampusEvents\CampusEvents.csproj
```

For the HTTPS launch profile, trust the local development certificate once
(`dotnet dev-certs https --trust`), then run:

```powershell
dotnet run --project .\src\CampusEvents\CampusEvents.csproj --launch-profile https
```

## Build, test, and dependency review

The integration tests create GUID-named SQL Server databases, apply real EF
migrations, and remove their isolated databases. By default they require
`(localdb)\MSSQLLocalDB`; `CEMS_TEST_SQLSERVER` can be used only with an
authorized disposable SQL Server `master` catalog. The test fixture creates
and drops its own GUID-named databases.

```powershell
dotnet restore .\CampusEvents.slnx
dotnet build .\CampusEvents.slnx -c Release --no-restore
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj -c Release --no-build
```

With .NET SDK 11, list vulnerable direct and transitive packages with:

```powershell
dotnet package list --project .\src\CampusEvents\CampusEvents.csproj --vulnerable --include-transitive
dotnet package list --project .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj --vulnerable --include-transitive
```

Record the SDK, package advisories, decisions, test results, and release evidence
in [Dependency-Audit.md](docs/Dependency-Audit.md) and the traceability document.
A clean local audit is not proof of an approved production dependency policy.

## Security and operations

State-changing forms use anti-forgery validation; authorization is enforced on
the server. Unexpected non-Development faults use a generic shared Error page.
Account Login and Register POSTs have a bounded fixed-window request limiter.
HTTP request logging is metadata-only (method, path, status, duration); it does
not include query strings, headers, cookies, or bodies.

Read [Production-Readiness.md](docs/Production-Readiness.md),
[Operations-SOP.md](docs/Operations-SOP.md), and
[Recovery-and-Incident-Response.md](docs/Recovery-and-Incident-Response.md)
before any non-local deployment. Host, credential, retention, recovery, and
institutional policy decisions not evidenced in those records remain pending
or blocked; do not infer them from local settings.

## Release handoff

Build and publish a Release output locally with:

```powershell
dotnet publish .\src\CampusEvents\CampusEvents.csproj -c Release -o .\artifacts\CampusEvents-Release
Compress-Archive -Path .\artifacts\CampusEvents-Release\* -DestinationPath .\artifacts\CampusEvents-Release.zip -Force
Get-FileHash .\artifacts\CampusEvents-Release.zip -Algorithm SHA256
```

Keep generated output out of source control. Record the source revision, digest,
build/test results, and unresolved deployment controls. Deployment and live
acceptance (`AC-012`) require a healthy deployed application and observed live
acceptance; local publication or CI alone does not satisfy that criterion.

### Latest Azure deployment status

On 2026-12-12, [CEMS Azure Deploy run #4](https://github.com/thecodemaster2024/CampusEvents/actions/runs/49020303831)
built commit `c66c94312d73840784e6b5ed02d2290189402fda`; all 81 tests passed
(0 failed, 0 skipped), and Azure OIDC authentication and ZIP deployment
succeeded. The release ZIP SHA-256 was
`995674F0AC97D1368F641C81E413A0BB95590607800A187DA93B77EB99832FC0`.
However, the live `/Events` smoke test returned HTTP 500, so the workflow
failed and this is **not a verified working deployment**. Do not use the
endpoint as the capstone's working URL until the failure is diagnosed and live
acceptance passes.

Last observed endpoint (currently unhealthy):
`https://cems-codemaster2024-hqc0fmf7bebcdtg5.belgiumcentral-01.azurewebsites.net/Events`.
