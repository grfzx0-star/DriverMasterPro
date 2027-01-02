# DriverMasterPro v0.2.1 — Release Notes

Read-only Windows inventory and diagnostic utility (.NET 10 / WPF, `net10.0-windows`).

## What changed since v0.2.0

Packaging only — no functional change to the application:

* The release archive now contains `README.txt` again (as v0.1.0 did).
  `README.md` is copied into the package by the publish job.
* The debug symbols are no longer shipped: `dotnet publish` runs with
  `-p:DebugType=none`, so `DriverMasterPro.pdb` is not part of the ZIP.
* Assembly version bumped to `0.2.1`.

## Fixes carried over from v0.2.0

| Finding | Change |
| --- | --- |
| **F-11** | `CM_PROB` symbols for problem codes 24 / 41 / 43 corrected to `CM_PROB_DEVICE_NOT_THERE`, `CM_PROB_LEGACY_SERVICE_NO_DEVICES`, `CM_PROB_FAILED_POST_START` |
| **F-10** | A scan that returns 0 devices is no longer stored as the latest snapshot; a localised status warning is shown instead |
| **F-19** | The scan time is displayed in local time and in the active language's culture instead of the raw UTC string |
| **F-21** | Dark `ComboBox` control template plus global `ComboBoxItem` style — language, scan-history and filter selectors are readable again |
| **F-22** | The diagnostic expander header now follows a language switch even when no row is selected |
| **F-16** | `README.md` corrected: the live WMI tests do run in hosted CI (`wmi-integration` job) |

## Verification

* Unit tests and live WMI integration tests run in GitHub Actions on `windows-latest`
  before the release job starts; the release job requires both to pass.
* Runtime evidence on the test machine: 167 devices, 165 without a reported problem,
  2 with a real Code 28 (`Multimediacontroller`, `Goodix Fingerprint Device`), matching a
  direct `Get-CimInstance Win32_PnPEntity` query.

## Checksum

```
SHA-256 (DriverMasterPro-v0.2.1-win-x64.zip):
{{SHA256}}
```

The same value is published next to the archive as
`DriverMasterPro-v0.2.1-win-x64.zip.sha256`. Verify with:

```powershell
Get-FileHash .\DriverMasterPro-v0.2.1-win-x64.zip -Algorithm SHA256
```

## Known limitations

* **The binary is not code-signed.** Windows Smart App Control blocks unsigned
  applications on launch (Code Integrity event 3077, policy `{0283ac0f-…}`). Until a
  trusted Authenticode certificate is available, users on systems with Smart App Control
  enabled must allow the app explicitly or build it locally. Publishing a ZIP and
  verifying a checksum are not a substitute for a signature.
* **F-05 (open):** seven sidebar/card labels (`WORKSPACE`, `SYSTEM STATUS`,
  `LOCAL DEVICE`, `Read-only monitoring`, `DEVICE INVENTORY`, `HEALTH STATUS`,
  `ATTENTION`) remain English in every language.
* **N-04 (cosmetic):** long diagnostic strings in the device table are truncated
  mid-word at the right edge.
* **F-21 popup state:** the closed selectors are visually verified in English, Arabic
  (RTL) and French; an opened-dropdown screenshot has not been captured yet.
* The application is **read-only**: it reads device data through a single WMI `SELECT`
  and never installs, updates, disables or removes drivers.
