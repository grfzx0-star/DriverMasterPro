# DriverMasterPro v0.2.2 — Release Notes

Read-only Windows inventory and diagnostic utility (.NET 10 / WPF, `net10.0-windows`).

## What changed since v0.2.1

* **F-05** — the last seven hardcoded English labels (`WORKSPACE`, `SYSTEM STATUS`,
  `LOCAL DEVICE`, `Read-only monitoring`, `DEVICE INVENTORY`, `HEALTH STATUS`,
  `ATTENTION`) are now localized for German, Arabic, English, French and Spanish.
* Assembly version bumped to `0.2.2`.

## Signing

The release job carries an optional Authenticode step. It runs only when the
repository secrets `SIGNING_PFX_BASE64` and `SIGNING_PFX_PASSWORD` are present;
without them the archive is published **unsigned**, exactly as before. See
`docs/SIGNING.md`.

* If the secrets are configured: `signtool sign` with a SHA-256 timestamp and
  `signtool verify /pa /v` run before packaging, and the job fails if verification
  fails. Check with
  `Get-AuthenticodeSignature .\DriverMasterPro.exe | Format-List Status`.
* If the secrets are absent: the binary in this release is **not signed**, and
  Windows Smart App Control blocks it on launch (Code Integrity event 3077,
  policy `{0283ac0f-fff1-49ae-ada1-8a933130cad6}`). Publishing a ZIP and a checksum
  is not a substitute for a signature.

## Fixes carried since v0.2.0

| Finding | Change |
| --- | --- |
| **F-11** | `CM_PROB` symbols for problem codes 24 / 41 / 43 corrected to `CM_PROB_DEVICE_NOT_THERE`, `CM_PROB_LEGACY_SERVICE_NO_DEVICES`, `CM_PROB_FAILED_POST_START` |
| **F-10** | A scan returning 0 devices is no longer stored as the latest snapshot; a localised status warning is shown |
| **F-19** | The scan time is displayed in local time and in the active language's culture |
| **F-21** | Dark `ComboBox` control template plus global `ComboBoxItem` style |
| **F-22** | The diagnostic expander header follows a language switch even without a selected row |
| **F-16** | `README.md` aligned with the hosted `wmi-integration` job |

## Checksum

```
SHA-256 (DriverMasterPro-v0.2.2-win-x64.zip):
{{SHA256}}
```

Published next to the archive as `DriverMasterPro-v0.2.2-win-x64.zip.sha256`.

## Known limitations

* **F-21 popup state** — the closed selectors are visually verified in English,
  Arabic (RTL) and French; an opened-dropdown screenshot is still outstanding.
* **F-05** — code-verified and covered by the localization golden test; a
  screenshot in Arabic/French showing the translated labels is still outstanding.
* **N-04 (cosmetic)** — long diagnostic strings in the device table are truncated
  mid-word at the right edge.
* The application is **read-only**: it reads device data through a single WMI
  `SELECT` and never installs, updates, disables or removes drivers.
