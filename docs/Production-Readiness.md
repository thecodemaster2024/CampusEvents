# Production readiness and operational control register

This register records bounded evidence and unresolved operating decisions. A
local test does not verify a production host. An Azure App Service target now
exists, but its latest deployment returns HTTP 500. No institutional owner,
approved operating policy, retention rule, time-zone policy, or recovery
objective has been supplied; those decisions are not inferred here.

## Status vocabulary

- **VERIFIED** — the exact local/code control described has been observed.
- **NOT VERIFIED** — required evidence has not been produced.
- **INCONCLUSIVE** — an attempt did not establish the control; the missing
  observation is named.
- **NOT APPLICABLE** — the control is outside the present deployment scope.
- **BLOCKED—HOST NOT SPECIFIED** — a real approved host is required.
- **BLOCKED—POLICY UNDECIDED** — an authorized policy decision is required.

Each follow-up names a responsible role. The individual is recorded as
**not designated** until the institution names them; no person is fabricated.

## Environment and configuration inventory

| Configuration or asset | Development source / observed state | Production source or owner | Review and status |
| --- | --- | --- | --- |
| `ConnectionStrings:DefaultConnection` | User Secrets; tests use isolated SQL Server databases | Azure App Service `https://cems-codemaster2024-hqc0fmf7bebcdtg5.belgiumcentral-01.azurewebsites.net`; exact effective production value/target has not been verified | **INCONCLUSIVE**. Run #4 deployed the Release ZIP, but `GET /Events` returned HTTP 500. Deployment operator/DBA (individuals not designated): verify protected configuration, target identity, SQL reachability and runtime access without exposing values. |
| `SeedAccounts:*` | Development-only Identity seed settings | Must not be deployed as production seed credentials | **VERIFIED** in application code. Application maintainer (individual not designated): retain the Development-only gate. |
| `ASPNETCORE_ENVIRONMENT` | Test hosts use `Testing`; local development uses Development | Azure App Service exists; effective Production setting has not been independently verified | **NOT VERIFIED**. Deployment operator (individual not designated): verify the environment and safe startup behavior without enabling Development seeding. |
| Application time zone and DST policy | `TimeProvider.GetLocalNow()` and local wall-clock `DateTime` are inherited; tests use fixed UTC−04 | Institution-approved time-zone identifier and DST policy | **BLOCKED—POLICY UNDECIDED**. Product/data owner (individual not designated): approve wall-clock interpretation and DST behavior. |
| Identity cookie | ASP.NET Core Identity cookie defaults with configured Login and AccessDenied paths | Host security owner | **NOT VERIFIED**. Host security owner (individual not designated): approve Secure/SameSite/lifetime/renewal behavior against HTTPS. |
| Data Protection key ring | No production persistence configuration observed | Azure App Service host exists; persistent key storage and custodian remain unverified | **BLOCKED—POLICY UNDECIDED**. Host security owner (individual not designated): define storage, sharing, rotation, backup and recovery. |
| Proxy, TLS, ports, SQL network | No forwarded-header middleware is configured; do not trust arbitrary forwarded headers | Azure App Service target exists; effective TLS and SQL network configuration has not been independently verified | **NOT VERIFIED**. Infrastructure operator (individual not designated): document trusted proxies, TLS, outbound IP rules and allowed SQL network paths. |
| HTTP log sink | HTTP middleware logs method, path, status and duration | Approved restricted sink | Code path verified locally; sink access and retention **BLOCKED—POLICY UNDECIDED**. Application/host operator (individuals not designated): approve access and retention. |

## Authority and privilege boundaries

Application roles, SQL Server administration and identity governance are
separate authorities. The ASP.NET Core `Administrator` role is not a SQL
Server administrator.

| Authority | Responsibility | Must not be implicitly granted | Status / follow-up |
| --- | --- | --- | --- |
| Application runtime SQL principal | Required normal-request EF Core and Identity reads/writes | `sa`, `sysadmin`, unrestricted schema changes, routine `db_owner` | **NOT VERIFIED**. Earlier operator checks reported `db_datareader`/`db_datawriter` membership, but hosted application connectivity and effective permissions have not been established. Deployment operator/DBA (individuals not designated): verify using approved requests and document the principal. |
| Migration/deployment SQL principal | Apply reviewed EF Core migrations during an approved release | Routine web-request use | **NOT VERIFIED**. Earlier operator checks reported four applied migration-history entries; separate migration authority and current schema compatibility still require confirmation. |
| SQL Server instance administrator / DBA | Instance administration, account provisioning, backup and restore | Automatic use as the application's SQL connection | **NOT VERIFIED**. Azure SQL resources exist; DBA authority and escalation path have not been recorded. |
| Identity/security authority | Privileged-account provisioning and governance | Automatic equivalence with Organizer or CEMS Administrator | **BLOCKED—POLICY UNDECIDED**. Security authority (individual not designated): approve role-grant review and self-grant controls. |
| Data/privacy owner | Approve participant-data use, retention and incident disclosure | Authority merely because someone can query SQL | **BLOCKED—POLICY UNDECIDED**. Data/privacy owner (individual not designated): approve access, retention and notification policy. |
| Host process identity | Run the application with minimum file, key-ring, socket and log permissions | Azure App Service exists; effective process identity and permissions have not been verified | **NOT VERIFIED**. Host operator (individual not designated): document and verify service identity. |

## Data-purpose and exposure inventory

| Data / association | Purpose and ordinary audience | Exposure surfaces and unresolved decision |
| --- | --- | --- |
| `ApplicationUser.DisplayName`, `Email` | Account identity; user self-service and permitted Organizer roster; Administrator account workflow | Browser, Identity database, backups and approved diagnostics. Data/privacy owner (individual not designated): set retention and disclosure rules. |
| Identity role membership and login state | Server authorization and permitted role administration | Identity database, protected administration screens and security-event metadata. Security authority (individual not designated): set grant review and log access. |
| `Event.OrganizerId` | Ownership checks and management views | Database and authorized management views. Application maintainer (individual not designated): retain server-side ownership checks. |
| Registration user/Event association and timestamp | Current registration, capacity and participant's own list; permitted Event roster | Browser, SQL database, backups, screenshots and exports. Data/privacy owner (individual not designated): decide post-event retention/deletion; no automatic history is added. |
| Role changes, cancellations, denied foreign roster requests, failed sign-ins | Bounded security evidence | Restricted logs only; access, integrity, retention and review process remain unapproved. Security/operations owner (individual not designated): approve log policy. |
| Backups, exports and student evidence | Recovery or verification | Must be access-controlled, encrypted where approved, and disposed of under policy. DBA/data owner (individuals not designated): approve locations and lifecycle. |

Security-event records use bounded action, server-resolved actor ID, target ID,
outcome and trace identifier. They must not include passwords, submitted
credentials, cookies, connection strings, participant email addresses, or
roster bodies. Integration tests assert these exclusions for failed sign-ins,
role grant/removal, foreign-roster denial, dual-role roster access, and
Administrator cancellation.

## Verified local controls

| Control ID | Decision | Evidence | Follow-up owner |
| --- | --- | --- | --- |
| `OPS-ACCOUNT-RATE-LIMITER` | **VERIFIED** | Login/Register POST integration tests observe five allowed requests, HTTP 429 with `Retry-After`, no user created on rejected Register, and a fresh path partition. | Application maintainer (individual not designated): preserve tests and re-evaluate the budget before deployment. |
| `OPS-ACCOUNT-POLICY` | **BLOCKED—POLICY UNDECIDED** | Code uses five requests per minute per endpoint/IP; Identity sign-in uses `lockoutOnFailure: false`. Institutional budget and account-lockout policy are not approved. | Application/product owner (individual not designated): approve budget, lockout threshold, duration and recovery behavior. |
| `OPS-HTTP-LOG-CODE` | **VERIFIED** | Non-Development test host captures normal GET, 429 and handled GET/POST 500 with HTTP logging category at Information; fields are method/path/status/duration. Secret, cookie, token, query, body and roster sentinels are absent. | Application maintainer (individual not designated): preserve allowlist and test. |
| `OPS-HTTP-LOG-POLICY` | **BLOCKED—POLICY UNDECIDED** | No approved production sink, access group, retention or tamper-resistance decision supplied. | Application/host operator (individuals not designated): approve sink access, retention and review. |
| `NFR-SEC-005-CODE` | **VERIFIED** | GET and POST controlled exceptions return generic, non-cacheable HTTP 500 content without exception details; shared Error view offers navigation and a reference ID. | Application maintainer (individual not designated): retain regression coverage. |
| `OPS-SECURITY-EVENTS` | **VERIFIED** | Test-only captures check failed-login, role grant/removal, foreign roster refusal/dual-role read and Admin cancellation event metadata and excluded PII/secrets. | Security/operations owner (individual not designated): approve restricted production log access and review. |
| `OPS-EVENT-LOCK-REUSE` | **INCONCLUSIVE** | SQL Server `UPDLOCK, HOLDLOCK` Event acquisition is centralized and reused inside transactions by Registration, Event lifecycle/Edit/Delete and cancellation writers. Existing relational tests cover Register/capacity-edit ordering and capacity invariants, but do not observe every required blocked/unblocked schedule in both orders. | Application maintainer (individual not designated): maintain transaction-before-lock protocol and add controlled paired schedules for the remaining lifecycle/cancellation pairs. |
| `OPS-SUPPLY` | **VERIFIED** | On 2026-12-11, .NET SDK 11.0.101 listed direct/transitive graphs for both projects and found no vulnerable packages from `https://api.nuget.org/v3/index.json`. | Release maintainer (individual not designated): rerun the audit for the committed release and review future advisories. |
| `OPS-RELEASE` | **PARTIAL** | GitHub Actions run #4 built and tested commit `c66c94312d73840784e6b5ed02d2290189402fda`, 81/81 tests passed, and uploaded the Release ZIP with SHA-256 `995674F0AC97D1368F641C81E413A0BB95590607800A187DA93B77EB99832FC0`. OIDC deployment succeeded; live `/Events` returned HTTP 500. | Release maintainer (individual not designated): retain the passing CI evidence; after fixing the live failure, redeploy and record successful smoke and acceptance evidence. |

## Recovery, incident response, and deployment decision

| Control | Decision | Evidence or blocker | Responsible follow-up |
| --- | --- | --- | --- |
| `OPS-SQL-PRIVILEGES` | **NOT VERIFIED** | Runtime/migration principal separation has not been tested against an approved host/database. | Deployment operator/DBA (individuals not designated): approve principals and least-privilege checks. |
| `OPS-RECOVERY` | **BLOCKED—POLICY UNDECIDED** | No approved backup/restore target, RPO/RTO or rehearsal evidence. | DBA/backup operator (individual not designated): set RPO/RTO, authorize an isolated rehearsal, record restore validation. |
| `OPS-INCIDENT` | **BLOCKED—POLICY UNDECIDED** | Procedures are drafted, but institutional incident contacts, notification rules and authority are unknown. | Security/operations owner and data/privacy owner (individuals not designated): approve contacts, containment and notification decisions. |
| `NFR-SEC-005-HOST` | **NOT VERIFIED** | Azure host exists; deployment run #4's `/Events` request returned HTTP 500. This does not establish whether the response was the expected safe error page or a successful application health check. | Deployment operator (individual not designated): diagnose the live failure using protected logs and verify the generic-error behavior safely. |
| `OPS-EVENT-LOCK-SCHEDULES` | **INCONCLUSIVE** | Shared lock protocol and existing Register/capacity-edit concurrency tests pass; no controlled SQL Server observation has yet proved each required cross-workflow blocked/unblocked schedule in both orders. | Application maintainer (individual not designated): add/execute bounded deterministic schedules or record the specific diagnostic and outcomes. |
| Accessibility, browser compatibility, performance and manual persistence | **NOT VERIFIED** | No approved two-browser/viewport/performance environment or manual evidence supplied. | QA/product owner (individual not designated): perform the documented manual checks and record observations. |
| `AC-012` deployment acceptance | **INCONCLUSIVE** | [CEMS Azure Deploy run #4](https://github.com/thecodemaster2024/CampusEvents/actions/runs/49020303831), commit `c66c94312d73840784e6b5ed02d2290189402fda`: OIDC and ZIP deployment succeeded, but `/Events` returned HTTP 500. No deployed actor acceptance has passed. | Deployment operator/instructor (individuals not designated): diagnose the HTTP 500, then execute live smoke and actor-acceptance checks. |

An Azure deployment has occurred, but it is not accepted or production-ready:
the live catalog failed with HTTP 500 and actor acceptance has not passed.
Institutional authorities and unresolved policies remain explicit release
gates.
