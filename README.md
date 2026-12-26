# DriverMasterPro (`v0.2 Foundation`)

[![Project](assets/badges/project.svg)](https://github.com/grfzx0-star/DriverMasterPro)
[![Platform](assets/badges/platform.svg)](https://github.com/grfzx0-star/DriverMasterPro/blob/main/DriverMasterPro.csproj)
[![Language](assets/badges/language.svg)](https://github.com/grfzx0-star/DriverMasterPro/blob/main/DriverMasterPro.csproj)
![License](assets/badges/license.svg)
[![Status](assets/badges/status.svg)](https://github.com/grfzx0-star/DriverMasterPro)

A Windows desktop inventory and diagnostic utility built with **C#**, **.NET 10**, and **WPF (MVVM)**.

> **Current Status:** `v0.2 Foundation` — **Read-only** hardware/driver inspection, SQLite scan history, and rule-based diagnostics. Driver installation, updating, or rollback is **not** implemented yet.

---

### Implemented Capabilities (`v0.2`)

* **WMI Abstraction & Inventory:** Enumerates hardware and driver states through a dedicated WMI abstraction layer without modifying system state.
* **SQLite Scan History:** Persists scan sessions and observations locally using `Microsoft.Data.Sqlite`.
* **Rule-Based Diagnostics:** Evaluates collected device/driver observations against deterministic rules to surface warnings and anomalies.
* **MVVM Separation:** Isolates UI views from ViewModels and underlying services for maintainability and testability.
* **Automated CI & Testing:** Runs unit and integration tests via GitHub Actions CI.

---

### Testing & CI Scope

* **Unit & Integration Tests:** Executed automatically in GitHub Actions CI on pushes and pull requests.
* **Live WMI Tests:** Require a live Windows hardware/WMI environment and are not part of standard hosted CI runs. Verify live WMI behavior locally before claiming hardware-level coverage.

---

### Roadmap (Planned — Not Yet Implemented)

* Driver package backup and export workflows.
* Controlled driver installation, update, and rollback operations.
* Extended diagnostic rule sets and reporting refinements.

---

### Engineering Approach

Follows a **Finish First, Optimize Later** approach: stabilize core read-only collection, persistence, and test verification before expanding into mutating system operations.
