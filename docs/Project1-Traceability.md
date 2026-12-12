# Project 1 — SRS traceability and acceptance evidence

This SRS matrix is independent of the operational-control decisions in
[Production-Readiness.md](Production-Readiness.md). A local code/test result does
not imply a host control is approved or that the SRS's manual qualities have
been met.

## Requirement status legend

- **PLANNED** — implementation has not started.
- **DEFERRED** — explicitly approved deferral.
- **PARTIAL** — only part of the requirement or its verification is complete.
- **IMPLEMENTED—UNVERIFIED** — implementation exists; required observed check
  has not yet been completed.
- **VERIFIED FOR LESSON SLICE** — the bounded behavior described in the evidence
  has passed; this is not a claim that every criterion in the family is met.
- **FAILED** — an executed check did not meet its expected result.

## SRS requirement and acceptance records

| Requirement / reference | Implementation / artifact | Verification / evidence | SRS status | Remaining evidence and responsible follow-up |
| --- | --- | --- | --- | --- |
| `UC-001`–`UC-008`; `AC-001`–`AC-007` | MVC controllers, Identity, Event/Registration/Admin workflows and Razor views under `src/CampusEvents/` | Full automated regressions are run locally; manual end-to-end actor and deployed checks are not complete | PARTIAL | QA/product owner (individual not designated): perform the actor/browser workflows and record outcome. |
| `FR-SRH-001`–`FR-SRH-009`; `AC-001` | `EventsController`, search model and catalog views | Existing catalog HTTP tests exercise public selection and paging; performance/browser evidence remains outstanding | PARTIAL | QA owner (individual not designated): verify all filter/page boundary cases and manual browser behavior. |
| `FR-ACC-001`–`FR-ACC-007`; `AC-002` | `AccountController`, Identity, login/register/logout views | `AuthenticationHttpTests` covers registration, sign-in/refusal, rate limiting and return-url behavior | VERIFIED FOR LESSON SLICE | Product/security owner (individual not designated): approve production account-abuse/lockout policy; see OPS decision separately. |
| `FR-EVT-001`–`FR-EVT-011`; `BR-EVT-*`; `AC-003` | `EventsController`, Event forms and `EventWriteLock` | `OrganizerEventHttpTests` covers lifecycle, ownership, validation, edit/delete and lock-protected writers | VERIFIED FOR LESSON SLICE | QA owner (individual not designated): complete manual two-Organizer workflow and requested forced interleaving evidence. |
| `FR-REG-001`–`FR-REG-008`; `BR-REG-*`; `AC-004`–`AC-005` | `RegistrationService`, `RegistrationsController`, SQL constraints and `EventWriteLock` | Service/HTTP relational tests cover duplicate, eligibility, capacity, registration cancellation and existing concurrent capacity/edit schedules | VERIFIED FOR LESSON SLICE | Application maintainer (individual not designated): preserve capacity tests; add deterministic paired lifecycle/registration schedules if required by the lesson matrix. |
| `FR-REG-009`–`FR-REG-010`; `AC-006` | Organizer registration view and Event-first authorized query | `OrganizerRegistration_OwnerForeignAndDualRoleScopesAreEnforced` covers owner, foreign denial and explicit dual-role exception | VERIFIED FOR LESSON SLICE | Data/privacy owner (individual not designated): perform manual restricted-roster review and approve retention/access policy. |
| `FR-ADM-001`–`FR-ADM-007`; `AC-007` | Admin Event, Category and Organizer-role controllers/views | Relational/HTTP tests cover Administrator authorization, cancellation, category uniqueness/deletion and role grant/removal | VERIFIED FOR LESSON SLICE | Security authority (individual not designated): approve production privileged-role provisioning and review policy. |
| `NFR-REL-001`; `AC-008` | EF Core SQL Server persistence and migrations | Integration tests create isolated migrated databases and inspect persisted state; an Azure deployment exists, but live catalog returns HTTP 500 and restart/deployment persistence has not been verified | PARTIAL | Deployment operator/DBA (individuals not designated): restore live service, then verify persistence and migration state in the deployed host. |
| `NFR-SEC-005`; SRS §11; `AC-009` | `Program.cs`, `HomeController`, shared `Error.cshtml` | `HomeErrorHttpTests`: GET/POST unexpected faults return generic, non-cacheable HTTP 500 without exception details; deployed `/Events` returned HTTP 500 in run #4, but safe host error behavior has not been confirmed | PARTIAL | Deployment operator (individual not designated): diagnose the deployed failure and verify safe-error behavior on the host. |
| `AC-010` | `tests/CampusEvents.Tests/` | Local Release test on 2026-12-11 — 81 passed, 0 failed, 0 skipped. GitHub Actions run #4 on commit `c66c94312d73840784e6b5ed02d2290189402fda` — 81 passed, 0 failed, 0 skipped. | VERIFIED FOR LESSON SLICE | Application maintainer (individual not designated): retain the run and artifact evidence for the final accepted release. |
| `NFR-SEC-001` | Role, ownership and direct-route guards | Authenticated HTTP tests cover representative positive/negative role and owner routes | VERIFIED FOR LESSON SLICE | Security reviewer (individual not designated): complete direct-route review across all protected endpoints. |
| `NFR-SEC-002` | ASP.NET Core Identity password verification | Identity configuration and login/registration HTTP tests; no plaintext password storage introduced | VERIFIED FOR LESSON SLICE | Application maintainer (individual not designated): preserve framework password handling and review production account policy. |
| `NFR-SEC-003` | Anti-forgery validation on state-changing forms | Tests cover protected POSTs and missing-token refusal in representative registration/Admin cancellation paths | VERIFIED FOR LESSON SLICE | Application maintainer (individual not designated): audit all state-changing endpoints after future changes. |
| `NFR-SEC-004` | Development user secrets and protected configuration | Repository input review and README describe user secrets; no production secret provider is available for inspection | PARTIAL | Host security owner (individual not designated): review approved host secret custody before deployment. |
| `NFR-PER-001` | Public browse and Details routes | No approved representative 500-Event/2,000-Registration dataset or measured latency record | NOT VERIFIED | QA/performance owner (individual not designated): conduct specified single-user measurement and record environment/durations. |
| `NFR-PER-002` | Composed public search/filter/paging query | Code review and existing catalog tests show SQL-side filtering/paging; representative SQL/query-plan evidence not recorded | VERIFIED FOR LESSON SLICE | Application maintainer (individual not designated): retain bounded query and capture SQL/query evidence if required. |
| `NFR-USA-001`–`NFR-USA-004` | Navigation, forms, feedback, confirmations and paging | Automated HTTP behavior exists; human usability session not performed | NOT VERIFIED | QA/product owner (individual not designated): execute manual scenarios and record observed issues. |
| `NFR-ACC-001`–`NFR-ACC-003` | Razor labels/headings, controls and paging | Static/automated test evidence only; keyboard and assistive-technology checks not performed | NOT VERIFIED | Accessibility reviewer (individual not designated): perform keyboard/markup checks and record findings. |
| `NFR-REL-002`–`NFR-REL-003` | Validation, transactions and row-lock coordination | Database/HTTP tests cover representative rejected writes and capacity constraints; every paired interleaving is not proven | VERIFIED FOR LESSON SLICE | Application maintainer (individual not designated): execute deterministic paired schedules specified by Lesson 09 or record them inconclusive. |
| `NFR-COM-001`–`NFR-COM-002` | Responsive Razor pages and project CSS | No two-browser and mobile/laptop viewport record supplied | NOT VERIFIED | QA owner (individual not designated): record browser versions, widths and outcomes. |
| `AC-011` | Security, usability, accessibility, reliability and compatibility evidence | Security and relational slices are covered; manual usability/accessibility/compatibility and performance checks are outstanding | PARTIAL | QA/product/security owners (individuals not designated): complete their respective manual checks. |
| `AC-012` | Release artifact and approved deployment | [CEMS Azure Deploy run #4](https://github.com/thecodemaster2024/CampusEvents/actions/runs/49020303831), commit `c66c94312d73840784e6b5ed02d2290189402fda`: OIDC and ZIP deployment succeeded; deployed `GET /Events` returned HTTP 500 and the workflow failed. Release ZIP SHA-256: `995674F0AC97D1368F641C81E413A0BB95590607800A187DA93B77EB99832FC0`. No live actor acceptance has passed. | PARTIAL | Deployment operator (individual not designated): diagnose and correct the live 500, verify HTTPS catalog, then perform and record UC-001–UC-008 and persistence checks. Do not mark VERIFIED until the live acceptance is complete. |
| `AC-013` | Root README and operational docs | Root README contains actual solution/project names, SDK/tooling, configuration, commands, test and operational links | VERIFIED FOR LESSON SLICE | Application maintainer (individual not designated): keep setup instructions aligned with repository changes. |

## Operational controls (not SRS requirement statuses)

| Control | Decision | Evidence / location | Responsible follow-up |
| --- | --- | --- | --- |
| `OPS-ACCOUNT-RATE-LIMITER` | VERIFIED | Account POST tests: allowed requests, 429/Retry-After, rejected registration creates no user | Application maintainer (individual not designated): preserve test and policy review. |
| `OPS-ACCOUNT-POLICY` | BLOCKED—POLICY UNDECIDED | Five/minute endpoint/IP budget is implemented; budget and Identity lockout policy lack approval | Application/product owner (individual not designated): approve budget and lockout decision. |
| `OPS-HTTP-LOG-CODE` | VERIFIED | Captured normal GET, 429, and GET/POST 500 with method/path/status/duration allowlist and negative-disclosure assertions | Application maintainer (individual not designated): preserve the safe allowlist and test. |
| `OPS-HTTP-LOG-POLICY` | BLOCKED—POLICY UNDECIDED | No approved production sink, access group or retention decision | Application/host operator (individuals not designated): approve sink access and retention. |
| `OPS-SECURITY-EVENTS` | VERIFIED for local code | Tests check failed login, role change, foreign-roster refusal/dual-role read and Admin cancellation logs without PII/secrets | Security/operations owner (individual not designated): approve restricted production log access and review. |
| `OPS-EVENT-LOCK-SCHEDULES` | INCONCLUSIVE | Shared SQL Server helper and existing Register/capacity-edit concurrency tests pass; deterministic SQL blocking observations for each Lesson 09 pair and both orders are outstanding | Application maintainer (individual not designated): execute the missing schedules with bounded timeouts and fresh persisted-state checks. |
| `OPS-SUPPLY` | VERIFIED | [Dependency-Audit.md](Dependency-Audit.md) records both direct/transitive graphs, SDK 11.0.101, the NuGet.org source, and zero findings from both vulnerability listings | Release maintainer (individual not designated): repeat for the committed release and review subsequent advisories. |
| `OPS-PRIV` | NOT VERIFIED | Runtime/migration principal separation has not been tested against an approved database | Deployment operator/DBA (individuals not designated): verify least privilege and record principal references. |
| `OPS-SECRETS` | NOT VERIFIED | Azure App Service deployment exists, but effective production secret, key-ring and proxy configuration has not been verified; the live catalog returns HTTP 500. | Host security owner (individual not designated): verify protected settings and approve custody/configuration without exposing values. |
| `OPS-RECOVERY` | BLOCKED—POLICY UNDECIDED | Backup target, restore rehearsal environment, and approved RPO/RTO are unspecified. | DBA/backup operator (individual not designated): set RPO/RTO and run an authorized isolated rehearsal. |
| `OPS-INCIDENT` | BLOCKED—POLICY UNDECIDED | Institutional incident contacts, escalation and notification rules are unspecified | Security/operations and data/privacy owners (individuals not designated): approve playbook authority and notification policy. |
| `OPS-RELEASE` | PARTIAL | GitHub Actions run #4 built and tested commit `c66c94312d73840784e6b5ed02d2290189402fda`, 81/81 tests passed, and uploaded the Release ZIP with SHA-256 `995674F0AC97D1368F641C81E413A0BB95590607800A187DA93B77EB99832FC0`. OIDC deployment succeeded; live `/Events` returned HTTP 500. | Release maintainer (individual not designated): retain the passing CI evidence; after fixing the live failure, redeploy and record successful smoke and acceptance evidence. |

## Evidence context

Repository: `CampusEvents.slnx`; target `net11.0`; SQL tests use isolated
LocalDB databases with real EF migrations. Local Release suite on 2026-12-11:
81/81 passed. GitHub Actions run #4 on 2026-12-12 built commit
`c66c94312d73840784e6b5ed02d2290189402fda`; 81 passed, 0 failed, 0 skipped.
The Release ZIP SHA-256 was
`995674F0AC97D1368F641C81E413A0BB95590607800A187DA93B77EB99832FC0`.
OIDC authentication and ZIP deployment succeeded, but the live `/Events`
request returned HTTP 500. Therefore deployment and live acceptance are
partial, not verified. The earlier uncommitted local package digest above is
historical only; it is not the deployed artifact. Institutional operating
policies, cost approval, backup/recovery decisions and live actor acceptance
remain unresolved.
