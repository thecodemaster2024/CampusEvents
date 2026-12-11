# CEMS Lesson 3 — Working Traceability Evidence

**Verification date:** 2026-12-11  
**Environment:** Windows; .NET SDK 11.0.101; ASP.NET Core Development; SQL Server LocalDB `(localdb)\MSSQLLocalDB`; application clock `TimeProvider.System`.  
**Test data:** Private `CampusEventsPaginationPracticeDb`, initially five baseline Events plus 52 guarded pagination-practice Events. The practice rows were removed after verification; five baseline records remain.  
**Commit reference:** Not created; commit authorization was declined.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 | Events Index and retained Details | Browser catalog and Details checks below; baseline catalog returned two eligible Events after cleanup | PARTIAL | Registration availability and previously Published/Cancelled Details policy remain outside this slice. |
| FR-SRH-001–002 | `EventsController.Index` | 18-test suite passed; EF SQL log showed Published/future predicates, chronological ordering, SQL `OFFSET`/`FETCH`, and bounded results | VERIFIED FOR LESSON SLICE | Generated SQL returned a page of at most the selected 10/25/50 rows. |
| FR-SRH-003 | Details action and View | Browser `GET /Events/Details/6` returned 200 with description, status, Category, location, dates, organizer, and capacity; missing ID returned 404 | VERIFIED FOR LESSON SLICE | Draft/missing 404 behavior also covered by automated tests. |
| FR-SRH-004 / FR-SRH-008 | Details scope | Availability calculations and previously Published/Cancelled direct-link policy were not implemented or asserted | PARTIAL / DEFERRED | Preserve as an explicit follow-up; current Details action serves Published records only. |
| FR-SRH-005–006 | Index predicates and GET form | Automated combined title/location and Category test passed; browser search + Academic Category returned 52 practice matches and retained criteria in paging links | VERIFIED FOR LESSON SLICE | A new filter submission started at page 1. |
| FR-SRH-007 | Index empty state | Unmatched search returned HTTP 200, readable status message, and no result range or pagination links | VERIFIED FOR LESSON SLICE |  |
| FR-SRH-009 | Count, bounds, and navigation | Browser verified 10/25/50 page sizes, first/last boundaries, filtered navigation state, Clear behavior, and last-page ranges | VERIFIED FOR LESSON SLICE | Practice dataset had 54 eligible public Events before cleanup; 52 matched the practice search. |
| SRS §11 | Page normalization | Browser: `page=abc` and `page=-3` rendered page 1; `page=999` clamped to page 6. Automated boundary cases passed. | VERIFIED FOR LESSON SLICE | Invalid explicit page sizes returned HTTP 400 with the shared explanation and Return to Events link. |
| NFR-PER-002 | Database query | EF command log showed server-side `COUNT`, filters, deterministic `ORDER BY`, `OFFSET`/`FETCH`, and category lookup; observed command durations were 1 ms, 4 ms, and 1 ms | PARTIAL | Query shape and page bounds verified locally; no representative performance benchmark was run. |
| NFR-ACC-001–003 / NFR-COM-002 | Razor and `site.css` | Keyboard focus reached the search field with `:focus-visible` and a solid outline. `/css/site.css` returned 200 `text/css`; no horizontal overflow at 1280, 900, or 375 px viewports. | VERIFIED FOR LESSON SLICE | Effective browser content widths were 1265, 885, and 360 px; grid rendered four, two, and one columns respectively. |
| AC-001 / AC-010 | Catalog and automated checks | `dotnet build src\CampusEvents\CampusEvents.csproj` succeeded with 0 warnings/errors; `dotnet test tests\CampusEvents.Tests\CampusEvents.Tests.csproj` passed 18/18. Browser and SQL evidence recorded above. | VERIFIED FOR LESSON SLICE | Does not close the explicitly deferred Details availability/Cancelled-event policy. |

## Browser and database evidence

All requests were sent to `http://127.0.0.1:5138` using the private Development database.

| Scenario | Observed result |
| --- | --- |
| `/Events?pageSize=10` | HTTP 200; 10 results; `Showing 1–10 of 54 events.`; page 1 of 6; Next and Last only. |
| `/Events?pageSize=25` | HTTP 200; 25 results; `Showing 1–25 of 54 events.`; page 1 of 3. |
| `/Events?pageSize=50` and `page=2` | HTTP 200; 50 results on page 1 and 4 results on page 2; final range `51–54 of 54`. |
| `/Events?pageSize=10&page=999` | HTTP 200; clamped to page 6; 4 results; final range `51–54 of 54`. |
| Search `Pagination Practice Workshop`, Academic, size 10, page 6 | HTTP 200; 2 results; `Showing 51–52 of 52 events.`; First/Previous links retained search, Category, and page size. |
| Filtered search, Academic, size 25, page 2 | HTTP 200; `Showing 26–50 of 52 events.`; First/Previous/Next/Last links all retained criteria. Clear removed search and Category, retained size 25, and returned to page 1. |
| Changing filters from a later page | Submitted `Library` from page 6; resulting URL omitted `page`, retained Category/size, and showed page 1. |
| Unmatched search | HTTP 200; no results message; no range and no pagination links. |
| `page=abc`, `page=-3` | HTTP 200; rendered the first page. |
| Unsupported `pageSize` values `0`, `-10`, `11`, `37`, `abc`, `1000000` | HTTP 400; each displayed “Choose a page size of 10, 25, or 50.” |
| Details and missing ID | `/Events/Details/6` returned HTTP 200 with the expected event facts; `/Events/Details/999999` returned HTTP 404. |
| Query and cleanup | Before cleanup, exactly 52 rows matched both the practice title and all cleanup guards; 5 other baseline Events remained. The guarded transaction removed 52 rows; afterward 0 practice rows and 5 total Events remained. |
| Post-cleanup catalog | HTTP 200; baseline `Library Research Night` and `Career Networking Lunch` displayed in chronological order; `Showing 1–2 of 2 events.` |

The EF SQL log for the filtered page showed the complete matching `COUNT(*)` and a separate ordered result query with title/location, Category, Published status, and future-start predicates followed by SQL Server `OFFSET`/`FETCH`. The practice database was private and disposable; no credentials were recorded.

The application has no temporary practice-data insertion or cleanup code in `Program.cs`. No migration history or baseline records were removed.
