# Recovery and incident response

These procedures are preparation material, not proof of a recovery rehearsal
or production incident authority. An Azure App Service exists, but its
operational approval, RPO/RTO, contacts, and institutional notification policy
are not documented; the designated owners must fill those decisions before
production operation. Never use real participant data in a classroom
rehearsal.

## Current observed service state

On 2026-12-12, the Azure App Service endpoint
`https://cems-codemaster2024-hqc0fmf7bebcdtg5.belgiumcentral-01.azurewebsites.net/Events`
was the target of run #4 for commit `c66c94312d73840784e6b5ed02d2290189402fda`.
OIDC login and ZIP deployment completed, but the live `/Events` request
returned HTTP 500. The failure cause has not been established, and no database
restore or recovery action has been performed. Use the initial safe-diagnosis
steps below and preserve sanitized evidence; do not change the database
target, restore data, or expose configuration values without approval.

## Outage and database-recovery runbook

### Initial safe diagnosis

1. Record the reported symptom, approximate UTC time, affected route, release
   identifier, and sanitized trace/correlation ID.
2. Check host/process health, current artifact and configuration-provider
   status without copying secret values.
3. Check restricted application diagnostics and HTTP status metadata. Do not
   expose exception details to users or paste credentials into the incident
   record.
4. Verify the configured SQL target identity and reachability using the
   approved operator procedure. Use the minimum required database privilege.
5. Inspect migration history and compare it with the reviewed artifact's
   expected schema. Do not run ad hoc schema changes or `EnsureCreated`.
6. If the service is unavailable, escalate to the named deployment operator
   and DBA. Do not restart repeatedly or change the target database without
   approval.

### Isolated restore sequence

Only the authorized DBA/backup operator may perform a restore:

1. Identify and validate the approved backup, encryption/key access, and
   selected recovery point.
2. Restore to a **separate isolated database**, not over the source.
3. Verify `__EFMigrationsHistory`, representative Event and Category
   relations, Identity accounts/roles, and current Registration rows against
   the approved recovery record. Avoid exporting real personal information.
4. Confirm restored application/schema compatibility and record sanitized
   evidence, operator, timestamps, and deviations.
5. Obtain explicit authority before changing the service connection or
   promoting the restored database.
6. Re-run the release smoke checks and validate persisted behavior.

**Rehearsal status:** Not executed. An authorized isolated restore target and
backup are not identified. DBA/backup operator (individual not designated):
select an isolated target and conduct the authorized rehearsal.

## Privileged-account and roster incident playbook

Scenario: an Administrator unexpectedly grants itself Organizer membership
and reads a foreign Event roster.

### Detect and contain

1. Security/operations owner (individual not designated) confirms the alert
   using restricted security-event metadata: action, server-resolved actor ID,
   target ID, outcome and trace ID. Do not put roster contents in the incident
   ticket.
2. Follow the institution's authority process to disable or restrict the
   suspected account and revoke active sessions. Do not independently delete
   the account, alter registrations, or remove evidence.
3. Preserve access-controlled, integrity-protected logs and relevant
   timestamps. Limit collection to the necessary account, role, Event access
   and trace records.
4. Security authority (individual not designated) decides credential reset,
   key/session response, and whether other privileged accounts require
   review. Do not rotate shared secrets without the host operator's change
   process.

### Investigate and recover

1. Determine which role changes and foreign-roster reads occurred, their
   outcomes, and the affected record identifiers. Distinguish attempted,
   denied and successful actions.
2. Data/privacy owner (individual not designated) determines whether the
   event is a reportable disclosure and applies approved notification and
   retention policy. No deadlines or recipients are invented here.
3. Restore least-privilege role membership only after the security authority
   approves the action. Verify owner/Administrator authorization behavior and
   ensure registration data was not altered.
4. Record root cause, scope, evidence custody, decisions, corrective actions,
   and review date without copying credentials, participant emails or roster
   bodies.
5. Conduct a post-incident review and update access controls, alerts and
   procedures through the approved change process.

## Objectives, ownership, and readiness

RPO (recovery point objective) and RTO (recovery time objective) have not been
approved. DBA/backup operator and service owner (individuals not designated):
propose and obtain institutional approval for both before production readiness.
Security/operations and data/privacy owners (individuals not designated):
name escalation contacts and approve incident notification, log access and
retention. Host security owner (individual not designated): approve key-ring
custody and session revocation procedures.

Until those decisions and an isolated restore rehearsal are recorded,
`OPS-RECOVERY` and `OPS-INCIDENT` remain blocked/not verified in
[Production-Readiness.md](Production-Readiness.md).
