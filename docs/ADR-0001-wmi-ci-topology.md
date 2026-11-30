# ADR-0001 — WMI Integration Tests in CI: Topology

- Status: **PROPOSED** (not implemented, not approved for implementation)
- Date: 2026-11 audit session
- Deciders: repository owner
- Scope: CI topology for `DriverMasterPro`. No effect on COLORText AI (separate HOLD).
- Related records: `EVIDENCE.md`, `U2-ANALYSIS.md`, `R4-SDK-RECORD.md`, `PROTECTION-REPORT-FINAL.md`

---

## Context

The repository contains two test projects:

| Project | Tests | Nature |
|---|---|---|
| `tests/DriverMasterPro.Tests` | 53 | deterministic, mocks/injected services, STA UI tests |
| `tests/DriverMasterPro.IntegrationTests` | 8 | **live WMI** against `\\.\root\cimv2` |

Facts established during the audit:

1. `DriverMasterPro` solution contains only the app and `DriverMasterPro.Tests`. The
   integration project is absent — `dotnet build DriverMasterPro.sln` emits 2 DLLs.
2. CI builds and runs only `DriverMasterPro.Tests`. The 8 WMI tests have **never run in
   CI**, at any point.
3. Locally all 8 pass (real WMI, this machine, 61/61 total, 0 skipped).
4. The WMI suite is a single WQL query:
   `SELECT Name, PNPDeviceID, Manufacturer, Status, ConfigManagerErrorCode FROM Win32_PnPEntity`
   on `\\.\root\cimv2` — via `WmiDeviceInventoryProvider.WmiScopePath`.
5. The CI gate is zero-tolerance: it throws unless `total > 0`, `passed == total`,
   `failed == 0`, `notExecuted == 0`.
6. Commit `f8aeba3` fixed blank PnP entity names with an "Unknown device" fallback, so the
   `LiveQuery_NeverProducesBlankDeviceNames` invariant is now defended in product code.
7. The ruleset has **no** required status checks, so nothing is enforced today. Any
   required-check design is greenfield.

## Decision

Adopt **Option 2 — a separate, automatic, advisory WMI Integration job**.

| Job | Check context | Merge-gating |
|---|---|---|
| `build-and-test` | `Build and test (Windows / .NET 10 / Release)` | **Required** (when Stage C lands) |
| `wmi-integration` | `WMI integration (live, advisory)` | **Advisory — not required** |

Both jobs live in the same workflow file so a single run shows both, and both fire on the
same events (`pull_request → main`, `push → main`, `push → feature/v0.2-foundation`).

## Why not Option 1 (same job)

The existing gate throws on any skip and any failure. Folding live-WMI into it would:

- couple **logic correctness** (unit tests) with **environment availability** (WMI service,
  device population, timing) in one un-diagnosable check;
- mean a runner-side WMI hiccup blocks a PR whose code is provably correct;
- leave no way to distinguish "your change broke the product" from "the runner had a bad
  day", which is exactly the failure this audit has been guarding against.

## Why not Option 3 (manual `workflow_dispatch` only)

It removes regression detection from the PR path entirely. A change to
`WmiDeviceInventoryProvider` could merge with the live query silently broken. Manual
execution solves runner noise by removing observation, not by isolating it.

## Why advisory-first, not required-first

A required check that reports nothing deadlocks a PR permanently ("Expected — waiting for
status to be reported"). Promoting an unproven live-WMI job to required before it has a
track record of stability on `windows-latest` is the same class of risk as the missing
`global.json`: a gate that looks like assurance but is actually an untested assumption.

## Consequences

### Positive
- Unit gate stays deterministic and stays the required one.
- WMI regressions become **visible on every PR** without being able to block one.
- TRX evidence for the live suite is archived per run.
- Promotion to required is a one-line ruleset change once stability is demonstrated.

### Negative / accepted
- A failing WMI job makes the **workflow run** appear red even though merge is permitted.
  Mitigation: the job name carries the word `advisory`, and the ADR records the intent.
  Deliberately **not** using `continue-on-error: true`, because hiding the failure would
  remove the only benefit of running it at all. Visibility over silence.
- The WMI job is expected to add roughly **+2 to +3 minutes** of Windows-runner time per
  run. This is an **initial estimate, not a measurement**: the figures available
  (restore ~0.7 s, warm build ~4 s / cold ~86 s, 8 tests ~7 s) were taken on a local
  machine, not on `windows-latest`, and before the WMI job had any NuGet cache step.
  The real number must be recorded after the first CI runs. (The job now carries a NuGet
  cache step with the same key as the core job, so it can reuse that cache; the first
  cold run is still expected to be the slowest.)
- The workflow file becomes larger; ownership cost is low.

## Failure-mode matrix — TARGET STATE ONLY

The matrix below describes the **intended end state after Stage C**, in which
`Build and test (Windows / .NET 10 / Release)` is the *only* required status check for
`main`. It is **not** a description of current behaviour.

Today no required checks exist at all (ruleset `26773600` has no `required_status_checks`
rule), so nothing is enforced in either direction. Additionally, legacy classic branch
protection and ruleset bypass actors remain **UNVERIFIED** (`401` without authentication
on `GET /branches/main/protection`). If legacy protection turns out to require additional
checks or approvals, every "merge allowed" cell below becomes conditional on those being
satisfied as well.

| Scenario | Core job | WMI job | Workflow run | Merge allowed (target state) |
|---|---|---|---|---|
| Everything green | ✅ | ✅ | green | ✅ |
| Unit test fails | ❌ | ✅ | red | ❌ (required check) |
| WMI fails, units green | ✅ | ❌ | red | ✅ (advisory) |
| WMI hangs | ✅ | timeout-20m | red | ✅ |
| No devices returned by WMI | ✅ | ❌ | red | ✅ |
| Runner has no WMI service | ✅ | ❌ | red | ✅ |

## Promotion criteria — WMI → Required

Promote only when **all** hold:

1. At least 10 consecutive automatic runs on `windows-latest` with zero failures and zero
   skips.
2. No test-level retries were introduced to reach that record.
3. The job's median wall time is under 5 minutes.
4. `global.json` is in place, so the WMI job and the unit job use the same SDK band.
5. A documented rollback exists (revert the ruleset entry) in case of runner-image changes.

## Out of scope of this ADR

- Required-check rule in the ruleset (separate authorization, Stage C).
- Merge authorization (Stage D — independent).
- COLORText AI (separate HOLD).

## Notes added after self-review (REVISE-1, REVISE-4)

### On `global.json` and SDK absence

If no `10.0.x` SDK is present on the runner, the job fails at SDK resolution with an
explicit error (`global.json` pin could not be satisfied). That is **intended behaviour,
not a flake**: a pin that silently falls back to another major defeats its own purpose.
The job must fail loudly and a human must update `global.json` deliberately.

### On TRX result location

`WMI_TRX_DIR` is declared at **job `env:` level**, resolved to
`${{ github.workspace }}\artifacts\wmi-trx` before any step executes. It is never
exported from inside a step and therefore cannot be empty when an earlier step fails.
It is a dedicated directory, so an artifact glob under it can never pick up TRX files
belonging to another test project.

Rejected alternative: falling back to `${{ env.WMI_TRX_DIR || env.RUNNER_TEMP }}`.
`RUNNER_TEMP` is a broad directory and a glob rooted there is not narrowly scoped.

### On the WMI test-count gate

The gate enforces a **minimum**, not an exact count, via the job-level variable
`WMI_MIN_TESTS: '8'`. Rationale: an exact-count rule (`$total -eq 8`) would turn every
added test into a red job until the workflow is edited, while a bare `$total -le 0` would
silently accept a shrinking suite. A named floor catches a disappearing test and tolerates
growth. The value must be kept in sync with
`tests/DriverMasterPro.IntegrationTests/Wmi/LiveWmiInventoryTests.cs` (currently 8 `[Fact]`
methods). When tests are added, raise the floor deliberately — that is the intended review
step, not an accident.

### On the inherited defect in the existing core job

The current `dotnet.yml` exports `TRX_DIR` from inside the test step (line 91) and uses it
in the upload step (line 127), so the same emptiness can occur there. This ADR does **not**
modify the existing job — keeping it byte-identical protects the required check name and
avoids touching a gate that currently has no ruleset enforcement. The core-job defect is
recorded separately as **F-1** in `DIFF-PREVIEW.md` for its own authorization.
