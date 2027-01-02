# DriverMasterPro v0.2.0 — Release Notes

Read-only Windows inventory and diagnostic utility (.NET 10 / WPF, `net10.0-windows`).

Build source: `main` at the tagged commit.

## Fixes since v0.1.0

| Finding | Change |
| --- | --- |
| **F-11** | `CM_PROB` symbols for problem codes 24 / 41 / 43 corrected to `CM_PROB_DEVICE_NOT_THERE`, `CM_PROB_LEGACY_SERVICE_NO_DEVICES`, `CM_PROB_FAILED_POST_START` (per Microsoft's Device Manager error table) |
| **F-10** | A scan that returns 0 devices is no longer stored as the latest snapshot; a localised status warning is shown instead |
| **F-19** | The scan time is displayed in local time and in the active language's culture instead of the raw UTC string (`Services/ScanTimeFormatter.cs`) |
| **F-21** | Dark `ComboBox` control template plus global `ComboBoxItem` style — the language, scan-history and filter selectors are readable again |
| **F-22** | The diagnostic expander header now follows a language switch even when no row is selected |
| **F-16** | `README.md` corrected: the live WMI tests do run in hosted CI (`wmi-integration` job on `windows-latest`) |

## Verification

* Unit tests: **99 passed, 0 failed** (GitHub Actions, `windows-latest`).
* Integration tests (live WMI): **8 passed, 0 failed**.
* Runtime evidence: 167 devices detected, 165 without a reported problem, 2 with a real Code 28
  (`Multimediacontroller`, `Goodix Fingerprint Device`), matching a direct
  `Get-CimInstance Win32_PnPEntity` query on the test machine.

## Checksum

```
SHA-256 (DriverMasterPro-v0.2.0-win-x64.zip):
{{SHA256}}
```

The same value is published next to the archive as
`DriverMasterPro-v0.2.0-win-x64.zip.sha256`. Verify with:

```powershell
Get-FileHash .\DriverMasterPro-v0.2.0-win-x64.zip -Algorithm SHA256
```

## Known limitations

* **The binary is not code-signed.** Windows Smart App Control blocks unsigned
  applications on launch (Code Integrity event 3077, policy `{0283ac0f-…}`).
  Until a trusted Authenticode certificate is available, users on systems with
  Smart App Control enabled must allow the app explicitly or build it locally.
* **F-05 (open):** seven sidebar/card labels (`WORKSPACE`, `SYSTEM STATUS`,
  `LOCAL DEVICE`, `Read-only monitoring`, `DEVICE INVENTORY`, `HEALTH STATUS`,
  `ATTENTION`) remain English in every language.
* **N-04 (cosmetic):** long diagnostic strings in the device table are truncated
  mid-word at the right edge.
* **F-21 popup state:** the closed selectors are visually verified in English,
  Arabic (RTL) and French; the opened dropdown appearance carries no screenshot
  yet.
* The application is **read-only**: it reads device data through a single WMI
  `SELECT` and never installs, updates, disables or removes drivers.
