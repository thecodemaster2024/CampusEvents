# CEMS Lesson 4 — Working Traceability Evidence

- Date: 2026-12-11
- Branch: `lesson-04`
- Commit: pending manual commit; current HEAD before these uncommitted changes is `81c7cf2`
- Application/test target: `net11.0`; .NET SDK `11.0.101`; EF Core `11.0.1` (instructor-approved)
- Database environment: SQL Server LocalDB, Development database `CampusEventsPaginationPracticeDb`; automated SQL tests use fixture-owned `CemsL02Test_<GUID>` databases

## Automated and database verification

- `dotnet build CampusEvents.slnx`: passed, 0 warnings and 0 errors.
- `dotnet test CampusEvents.slnx --no-build --logger "console;verbosity=normal"`: 26 passed, 0 failed, 0 skipped.
- HTTP sign-in smoke against the local Development application: Organizer and Administrator sign-in, Participant identity and role display, logout, and protected-page denial after logout passed. Secret values were used locally and were not recorded.
- Legacy normalized-email conflict: rejected before role creation in a disposable, migrated SQL Server database. The fixture removed its database; no `CemsL02Test_` databases remained afterward.
- Development Identity verification: both stable classroom IDs have matching normalized email/username fields, password hashes, security stamps, and their expected role memberships.
- Ownership/data continuity: `seed-organizer-001` remains unchanged; Event IDs 1–5 still reference it. The practice database contains 2 users, 5 Events, and 3 Categories. Both existing Event check constraints remain present.
- Migration history in `CampusEventsPaginationPracticeDb` includes `20261211034007_InitialCemsCatalog` and `20261211161517_AddIdentityAuthentication`. The Identity migration adds Identity fields, tables, and indexes; it does not replace the existing Users, Events, or Categories tables.
- Classroom passwords are unique, randomly generated, reset through ASP.NET Identity, and stored in Development User Secrets. No password values are included here.

## Browser observations

- Anonymous `/Events` shows Register and Login navigation and the two Published upcoming sample Events; the five stored Events remain intact.
- `/Account/Register` and `/Account/Login` render their expected forms.
- The Register form has no horizontal overflow at 390px or 1280px; all four labels target their matching inputs and autocomplete hints are present.
- Keyboard Tab order reached DisplayName, Email, Password, and ConfirmPassword in order; each received `:focus-visible` at 390px.
- Organizer and Administrator HTTP sign-in each reached `/Participant`, displayed the signed-in identity and role, and logged out successfully.

| SRS reference | Implementation | Check | Result |
| --- | --- | --- | --- |
| UC-002, FR-ACC-001–002 | Register action and Identity store | Registration, duplicate email, and persisted account count | Automated HTTP tests passed |
| FR-ACC-003–004 | Login and `SignInManager` | Successful sign-in; unknown email and wrong password use the same error | Automated tests and local Development sign-in passed |
| FR-ACC-005, NFR-SEC-003 | Antiforgery-protected Logout POST | Missing token rejected; logout ends the signed-in session | Automated tests and local Development smoke passed |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | `[Authorize]` Participant endpoint and role-protected test endpoint | Anonymous challenge, Participant access, Organizer role boundary, and AccessDenied page | Automated HTTP tests passed |
| FR-ACC-007 | Local return URL processing | Protected-route return and external-URL fallback | Automated HTTP tests passed |
| NFR-SEC-001–002 | Identity configuration, migration, and roles | Schema migration, seeded roles, and retained Event ownership | SQL Server checks passed on the authorized practice database |
| NFR-SEC-004–005 | Development User Secrets and safe login errors | Strong unique local secrets; no credential disclosure; generic login error | Secret checks and automated tests passed |
| AC-002, AC-010 | Account and catalog regression suites | Full suite plus public catalog/browser checks | 26 automated tests passed; Events and account forms rendered |

Migration upgrade: pre-migration baseline was 1 user, 5 Events, and 3 Categories. After migration and Development provisioning, the original Organizer ID and all five `Events.OrganizerId` references are unchanged; the Administrator is an additional user. The migration and seeding were applied only to `CampusEventsPaginationPracticeDb`; `CampusEventsDb` was not migrated.

Commit remains the user's responsibility. Before committing, review the complete working-tree diff and confirm no secrets or temporary utilities are staged.
