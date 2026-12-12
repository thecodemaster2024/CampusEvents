# Operations SOP — Release and deployment handoff

## Purpose and authority

This procedure describes the required sequence for a reviewed release. It does
not authorize a deployment. An approved host, named operators, database
principals, protected settings, backup decision, and change window must be
identified before use. Current blockers are tracked in
[Production-Readiness.md](Production-Readiness.md).

**Required roles:** change approver, application/release maintainer, deployment
operator, DBA/backup operator, and verifier. Individual names are not yet
designated; the approver must record them in the change record before a real
deployment.

## Release record

Record before starting:

- change/ticket and approval;
- target environment and verified database identity;
- source branch and exact commit;
- Release artifact name and SHA-256;
- SDK, restore/build/test results, package audit result and CI run;
- migration review, current schema state and recovery point;
- runtime and migration principal references (never their secret values);
- operator, independent reviewer, change window and rollback decision owner.

## Procedure

### 1. Approve

1. Confirm the change owner, independent reviewer, target, impact, and window.
2. Verify required release controls are `VERIFIED` or have an explicitly
   approved exception. `BLOCKED` controls are not implicitly waived.
3. Confirm the exact source revision and artifact digest match the reviewed
   evidence.
4. Record the go/no-go decision and approver.

### 2. Preflight

1. Verify the host and database identity using the approved operator workflow;
   stop if the target is ambiguous.
2. Confirm protected configuration exists without copying values into logs or
   evidence. Confirm Production environment, TLS, trusted proxy configuration,
   cookie/key-ring plan, and restricted log sink.
3. Check current migration history and compatibility of the artifact with the
   target schema. Review migration SQL and data impact.
4. Confirm a recent, recoverable backup or an approved recovery alternative,
   and identify who can restore it. Do not invent RPO/RTO.
5. Confirm runtime and migration identities are distinct and least-privileged
   for their respective tasks.

### 3. Change

1. Follow the host's approved deployment mechanism to apply only the reviewed
   migration using the migration identity.
2. Promote the exact checksum-verified Release artifact.
3. Apply environment settings through the approved protected configuration
   provider. Never put secrets in source control, shell history, screenshots,
   or the release record.
4. Record command/tool versions, time, operator, artifact, migration result,
   and change identifier. Do not substitute `EnsureCreated`, database drops,
   or a database rebuild for a reviewed migration.

### 4. Verify

Using approved disposable accounts and test records:

1. Confirm application startup, TLS and the expected generic fault behavior.
2. Check the public Events catalog and a normal Details page.
3. Check Participant registration and own-registration view, then an allowed
   Organizer ownership workflow and an Administrator-only workflow.
4. Confirm denied roles/resources remain denied and anti-forgery is enforced.
5. Confirm persisted state and migration history using the approved verifier.
6. Confirm HTTP 429 and metadata-only status logging without exposing request
   bodies, headers, cookies, tokens, query values or roster data.
7. Record status, timestamp, artifact digest, database/schema identity,
   sanitized trace IDs and actual outcomes. Do not record participant data.

### 5. Failure and rollback decision

1. Stop promotion when an essential check fails. Preserve sanitized logs and
   the change record.
2. The designated change authority chooses among code rollback, redeployment
   of the prior compatible artifact, forward correction, or database recovery.
3. A binary rollback does not restore rows changed by a destructive migration.
   The DBA/backup operator must assess schema/data compatibility and authorize
   any restore.
4. Verify the selected recovery action with the same checks above and record
   the decision, responsible operator, impact and communications.

## Current handoff state

An Azure App Service deployment has been observed at
`https://cems-codemaster2024-hqc0fmf7bebcdtg5.belgiumcentral-01.azurewebsites.net`,
but this SOP is not an authorization or acceptance record. On 2026-12-12,
[CEMS Azure Deploy run #4](https://github.com/thecodemaster2024/CampusEvents/actions/runs/49020303831)
for commit `c66c94312d73840784e6b5ed02d2290189402fda` passed CI (81 tests),
authenticated with OIDC, and reported a successful ZIP deployment. The live
`/Events` smoke test returned HTTP 500 and the workflow failed. The cause is
unknown; no live actor acceptance has passed.

The run recorded Release ZIP SHA-256
`995674F0AC97D1368F641C81E413A0BB95590607800A187DA93B77EB99832FC0`.
Deployment, database, network, and production-setting follow-up must use
protected diagnostics and the approved target; do not copy secret values into
logs or evidence. Named approvers/operators, approved cost, backup/recovery
target, RPO/RTO, key-ring custody and institutional operating policies remain
unrecorded. Treat the release as **deployed but not accepted** until the live
failure is resolved and verification is completed.
