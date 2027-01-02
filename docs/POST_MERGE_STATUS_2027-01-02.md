# DriverMasterPro — Post-Merge Status (2027-01-02)

State of `main` after PR #11 (`c73212a`), which merged the audit findings
F-11, F-10, F-19 and F-21.

## Merged

| Finding | What changed | Commit on the feature branch |
| --- | --- | --- |
| **F-11** | `CM_PROB` symbols for codes 24 / 41 / 43 corrected to `CM_PROB_DEVICE_NOT_THERE`, `CM_PROB_LEGACY_SERVICE_NO_DEVICES`, `CM_PROB_FAILED_POST_START`; new theory with three `[InlineData]` rows | `5d449a4` |
| **F-10** | A scan that returns 0 devices is no longer persisted; localised status warning; new UI test | `927e63c` |
| **F-19** | Scan time is rendered in local time instead of the raw UTC string (`Services/ScanTimeFormatter.cs`, `CurrentCulture()` per language, `ar-EG` rather than Hijri `ar-SA`); 8 tests | `f50aadd` |
| **F-21** | Dedicated dark `ComboBox` control template plus a global `ComboBoxItem` style (contrast defect: light on light) | `0c54c6a` |

Merge commit on `main`: `c73212a`.

## CI evidence

* Run `53281866483` (push to `main`): **success** — 98 unit tests, 8 integration tests.
* Earlier per-branch runs: `53279584731` (F-11), `53279704037` (F-10, 90 unit), `53280142121` (F-19, 98 unit).
* Reports of these runs came from GitHub Actions itself (`gh run view --log`).

## Still open

| Item | Status |
| --- | --- |
| **F-21 visual acceptance** | **NOT VERIFIED.** Compiler-checked only. Local visual check is blocked by Smart App Control (Event 3077, policy `{0283ac0f-…}`), which rejects every newly built unsigned `DriverMasterPro.dll`. Acceptance needs `dotnet run` on a machine without SAC, or a signed dev build. |
| **F-16 documentation drift** | Fixed in this change: `README.md` now states that the live WMI tests do run in hosted CI (`wmi-integration` job on `windows-latest`). |
| **Release** | **NOT READY.** The published `v0.1.0` download is still unsigned (`ProductVersion 1.0.0+288e300`, `NotSigned`). A signed `v0.2.0` artefact from `c73212a` with a published SHA-256 has not been produced. |
| **F-04 / F-12 / F-02 / F-13 / F-14 / F-15 / F-17 / F-18** | Unchanged from the static audit; not exercised at runtime. |

## Open question carried forward

* F-08 (a missing `ConfigManagerErrorCode` must not read as `OK`) is covered by the
  existing tests `Resolve_LeavesMissingProblemCodeUnknownEvenWhenStatusIsOk` and
  `Resolve_DoesNotCallConflictingWmiStatusHealthy`, both green in CI. On the audited
  machine there are zero null codes, so the path is only verified by that test.
