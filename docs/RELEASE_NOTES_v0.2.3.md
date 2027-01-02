# DriverMasterPro v0.2.3 — Release Notes

Read-only Windows inventory and diagnostic utility (.NET 10 / WPF, `net10.0-windows`).

## What changed since v0.2.2

* **N-04** — the device table no longer truncates a diagnostic message mid-word without a way
  to read it: every column now has a `MinWidth`, the `Gemeldeter Befund` column is weighted
  `3*` (was `2*`), and `Gerät`, `Hersteller` and `Gemeldeter Befund` use
  `TextTrimming="CharacterEllipsis"` with a `ToolTip` that carries the full value.
* Assembly version bumped to `0.2.3`.

## Signing

The release job carries an optional Authenticode step. It runs only when the repository
secrets `SIGNING_PFX_BASE64` and `SIGNING_PFX_PASSWORD` are present; without them the
archive is published **unsigned**, exactly as in v0.2.1 / v0.2.2. See `docs/SIGNING.md`.

* With the secrets the job signs the executable with a SHA-256 timestamp and verifies the
  signature before packaging; it fails if verification fails. Verify with
  `Get-AuthenticodeSignature .\DriverMasterPro.exe | Format-List Status` → expect `Valid`.
* Without the secrets: the binary is **not signed** and Windows Smart App Control blocks it
  on launch (Code Integrity event 3077, policy `{0283ac0f-fff1-49ae-ada1-8a933130cad6}`).

## Fixes carried since v0.2.0

| Finding | Change |
| --- | --- |
| **F-11** | `CM_PROB` symbols for codes 24 / 41 / 43 corrected |
| **F-10** | A scan returning 0 devices is no longer stored as the latest snapshot |
| **F-19** | Scan time displayed in local time and the active language's culture |
| **F-21** | Dark `ComboBox` control template plus global `ComboBoxItem` style |
| **F-22** | The diagnostic expander header follows a language switch without a selected row |
| **F-16** | `README.md` aligned with the hosted `wmi-integration` job |
| **F-05** | The last seven hardcoded English labels localized for de / ar / en / fr / es |

## Checksum

```
SHA-256 (DriverMasterPro-v0.2.3-win-x64.zip):
{{SHA256}}
```

Published next to the archive as `DriverMasterPro-v0.2.3-win-x64.zip.sha256`.

## Known limitations

* **N-04 visual** — the column widths, ellipsis and tooltip behaviour are not yet visually
  verified (Smart App Control blocks every locally built, unsigned binary).
* **F-21 popup state** — the closed selectors are visually verified in English, Arabic (RTL)
  and French; an opened-dropdown screenshot is still outstanding.
* **F-05 visual** — code-verified and covered by the localization golden test; a screenshot
  in Arabic/French showing the translated labels is still outstanding.
* At the minimum window width (`MinWidth="900"`) the column minimum widths (800 px) exceed the
  available content width (~650 px), so a horizontal scrollbar appears instead of clipping.
* The application is **read-only**: it reads device data through a single WMI `SELECT` and
  never installs, updates, disables or removes drivers.
