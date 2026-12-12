# Dependency and release-input audit

Observed 2026-12-11 with .NET SDK 11.0.101, target `net11.0`, after restore.
NuGet source used: `https://api.nuget.org/v3/index.json`.

Commands:

```powershell
dotnet package list --project .\src\CampusEvents\CampusEvents.csproj --include-transitive
dotnet package list --project .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj --include-transitive
dotnet package list --project .\src\CampusEvents\CampusEvents.csproj --vulnerable --include-transitive
dotnet package list --project .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj --vulnerable --include-transitive
```

Both vulnerability listings completed successfully and reported **no vulnerable
packages from the configured source**. No advisory IDs or severities were
reported; no package changes or exceptions were made. Repeat the audit for the
committed release revision because this evidence was collected from an
uncommitted working tree.

## Application project

| Scope | Package | Resolved version |
| --- | --- | --- |
| Direct | Microsoft.AspNetCore.Identity.EntityFrameworkCore | 11.0.1 |
| Direct | Microsoft.EntityFrameworkCore.Design | 11.0.1 |
| Direct | Microsoft.EntityFrameworkCore.SqlServer | 11.0.1 |
| Transitive | Humanizer.Core | 3.0.10 |
| Transitive | Microsoft.Bcl.Cryptography | 9.0.21 |
| Transitive | Microsoft.Build.Framework | 18.9.6 |
| Transitive | Microsoft.CodeAnalysis.Analyzers | 5.9.0-1.26328.17 |
| Transitive | Microsoft.CodeAnalysis.Common | 5.9.0 |
| Transitive | Microsoft.CodeAnalysis.CSharp | 5.9.0 |
| Transitive | Microsoft.CodeAnalysis.CSharp.Workspaces | 5.9.0 |
| Transitive | Microsoft.CodeAnalysis.Workspaces.Common | 5.9.0 |
| Transitive | Microsoft.CodeAnalysis.Workspaces.MSBuild | 5.9.0 |
| Transitive | Microsoft.Data.SqlClient | 7.1.2 |
| Transitive | Microsoft.Data.SqlClient.Extensions.Abstractions | 7.1.2 |
| Transitive | Microsoft.Data.SqlClient.Internal.Logging | 7.1.2 |
| Transitive | Microsoft.Data.SqlClient.SNI.runtime | 7.1.2 |
| Transitive | Microsoft.EntityFrameworkCore | 11.0.1 |
| Transitive | Microsoft.EntityFrameworkCore.Abstractions | 11.0.1 |
| Transitive | Microsoft.EntityFrameworkCore.Analyzers | 11.0.1 |
| Transitive | Microsoft.EntityFrameworkCore.Relational | 11.0.1 |
| Transitive | Microsoft.Extensions.DependencyModel | 11.0.1 |
| Transitive | Microsoft.IdentityModel.Abstractions | 8.16.0 |
| Transitive | Microsoft.IdentityModel.JsonWebTokens | 8.16.0 |
| Transitive | Microsoft.IdentityModel.Logging | 8.16.0 |
| Transitive | Microsoft.IdentityModel.Protocols | 8.16.0 |
| Transitive | Microsoft.IdentityModel.Protocols.OpenIdConnect | 8.16.0 |
| Transitive | Microsoft.IdentityModel.Tokens | 8.16.0 |
| Transitive | Microsoft.NET.StringTools | 18.9.6 |
| Transitive | Microsoft.SqlServer.Server | 1.0.0 |
| Transitive | Microsoft.VisualStudio.SolutionPersistence | 1.0.52 |
| Transitive | Mono.TextTemplating | 3.0.0 |
| Transitive | System.CodeDom | 6.0.0 |
| Transitive | System.Composition | 10.0.1 |
| Transitive | System.Composition.AttributedModel | 10.0.1 |
| Transitive | System.Composition.Convention | 10.0.1 |
| Transitive | System.Composition.Hosting | 10.0.1 |
| Transitive | System.Composition.Runtime | 10.0.1 |
| Transitive | System.Composition.TypedParts | 10.0.1 |
| Transitive | System.Configuration.ConfigurationManager | 9.0.21 |
| Transitive | System.IdentityModel.Tokens.Jwt | 8.16.0 |
| Transitive | System.Security.Cryptography.ProtectedData | 9.0.21 |

## Test project

| Scope | Package | Resolved version |
| --- | --- | --- |
| Direct | coverlet.collector | 6.0.4 |
| Direct | Microsoft.AspNetCore.Mvc.Testing | 11.0.1 |
| Direct | Microsoft.EntityFrameworkCore.InMemory | 11.0.1 |
| Direct | Microsoft.Extensions.TimeProvider.Testing | 11.1.0 |
| Direct | Microsoft.NET.Test.Sdk | 17.14.1 |
| Direct | xunit | 2.9.3 |
| Direct | xunit.runner.visualstudio | 3.1.5 |
| Transitive | Microsoft.AspNetCore.Cryptography.Internal | 11.0.1 |
| Transitive | Microsoft.AspNetCore.Cryptography.KeyDerivation | 11.0.1 |
| Transitive | Microsoft.AspNetCore.Identity.EntityFrameworkCore | 11.0.1 |
| Transitive | Microsoft.AspNetCore.TestHost | 11.0.1 |
| Transitive | Microsoft.Bcl.Cryptography | 9.0.21 |
| Transitive | Microsoft.CodeCoverage | 17.14.1 |
| Transitive | Microsoft.Data.SqlClient | 7.1.2 |
| Transitive | Microsoft.Data.SqlClient.Extensions.Abstractions | 7.1.2 |
| Transitive | Microsoft.Data.SqlClient.Internal.Logging | 7.1.2 |
| Transitive | Microsoft.Data.SqlClient.SNI.runtime | 7.1.2 |
| Transitive | Microsoft.EntityFrameworkCore | 11.0.1 |
| Transitive | Microsoft.EntityFrameworkCore.Abstractions | 11.0.1 |
| Transitive | Microsoft.EntityFrameworkCore.Analyzers | 11.0.1 |
| Transitive | Microsoft.EntityFrameworkCore.Relational | 11.0.1 |
| Transitive | Microsoft.EntityFrameworkCore.SqlServer | 11.0.1 |
| Transitive | Microsoft.Extensions.Caching.Memory | 11.0.1 |
| Transitive | Microsoft.Extensions.Configuration | 11.0.1 |
| Transitive | Microsoft.Extensions.Configuration.Binder | 11.0.1 |
| Transitive | Microsoft.Extensions.Configuration.CommandLine | 11.0.1 |
| Transitive | Microsoft.Extensions.Configuration.EnvironmentVariables | 11.0.1 |
| Transitive | Microsoft.Extensions.Configuration.FileExtensions | 11.0.1 |
| Transitive | Microsoft.Extensions.Configuration.Json | 11.0.1 |
| Transitive | Microsoft.Extensions.Configuration.UserSecrets | 11.0.1 |
| Transitive | Microsoft.Extensions.DependencyInjection | 11.0.1 |
| Transitive | Microsoft.Extensions.DependencyModel | 11.0.1 |
| Transitive | Microsoft.Extensions.Diagnostics | 11.0.1 |
| Transitive | Microsoft.Extensions.FileProviders.Physical | 11.0.1 |
| Transitive | Microsoft.Extensions.FileSystemGlobbing | 11.0.1 |
| Transitive | Microsoft.Extensions.Hosting | 11.0.1 |
| Transitive | Microsoft.Extensions.Identity.Core | 11.0.1 |
| Transitive | Microsoft.Extensions.Identity.Stores | 11.0.1 |
| Transitive | Microsoft.Extensions.Logging | 11.0.1 |
| Transitive | Microsoft.Extensions.Logging.Configuration | 11.0.1 |
| Transitive | Microsoft.Extensions.Logging.Console | 11.0.1 |
| Transitive | Microsoft.Extensions.Logging.Debug | 11.0.1 |
| Transitive | Microsoft.Extensions.Logging.EventLog | 11.0.1 |
| Transitive | Microsoft.Extensions.Logging.EventSource | 11.0.1 |
| Transitive | Microsoft.Extensions.Options.ConfigurationExtensions | 11.0.1 |
| Transitive | Microsoft.IdentityModel.Abstractions | 8.16.0 |
| Transitive | Microsoft.IdentityModel.JsonWebTokens | 8.16.0 |
| Transitive | Microsoft.IdentityModel.Logging | 8.16.0 |
| Transitive | Microsoft.IdentityModel.Protocols | 8.16.0 |
| Transitive | Microsoft.IdentityModel.Protocols.OpenIdConnect | 8.16.0 |
| Transitive | Microsoft.IdentityModel.Tokens | 8.16.0 |
| Transitive | Microsoft.SqlServer.Server | 1.0.0 |
| Transitive | Microsoft.TestPlatform.ObjectModel | 17.14.1 |
| Transitive | Microsoft.TestPlatform.TestHost | 17.14.1 |
| Transitive | Newtonsoft.Json | 13.0.3 |
| Transitive | System.Configuration.ConfigurationManager | 9.0.21 |
| Transitive | System.Diagnostics.EventLog | 11.0.1 |
| Transitive | System.IdentityModel.Tokens.Jwt | 8.16.0 |
| Transitive | System.Security.Cryptography.Pkcs | 11.0.1 |
| Transitive | System.Security.Cryptography.ProtectedData | 9.0.21 |
| Transitive | System.Threading.RateLimiting | 9.0.21 |
| Transitive | xunit.abstractions | 2.0.3 |
| Transitive | xunit.analyzers | 1.18.0 |
| Transitive | xunit.assert | 2.9.3 |
| Transitive | xunit.core | 2.9.3 |
| Transitive | xunit.extensibility.core | 2.9.3 |
| Transitive | xunit.extensibility.execution | 2.9.3 |

## Release inputs

- Release build/tests: 81 passed, 0 failed, 0 skipped on 2026-12-11.
- Local archive: `artifacts/CampusEvents-Release.zip`.
- SHA-256: `839C86969898DBD605639B573DD4C3A8CEF94D5AF75431447CEAB0B053E198AA`.
- The package was produced from the uncommitted `lesson-09` working tree. It is
  not tied to an approved commit and must be rebuilt from the user's committed
  revision before any deployment.
- GitHub Actions workflow is added but has not run remotely; no CI result is
  claimed.
