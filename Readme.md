# License System Management (DVLD)

A complete desktop system for managing a Driving Vehicle License Department (DVLD), covering the full paper trail of a real licensing office: registering a person's data, submitting an application, taking the required tests, and finally issuing the license itself (local or international) — plus renewing it or replacing it if it's lost or damaged.

The project is built in **C#** on **.NET Framework 4.8** using **Windows Forms**, following a classic **3-Tier Architecture**: a presentation layer, a business logic layer, and a data access layer, on top of a **SQL Server** database.

---

## 🏗️ Architecture (3-Tier)

```
DVLD_Project/
├── DVLDPresentationLayer/   → User interface (Windows Forms)
├── DVLDBussinessLayer/      → Business logic and rules
├── DVLDDataAccessLayer/     → Database access (ADO.NET)
└── DataBase/
    └── CreateDB.sql         → Full database creation script
```

Each layer only talks to the one directly next to it: the Presentation Layer calls into the Business Layer, and the Business Layer is the only one that calls into the Data Access Layer. This separation keeps validation logic and business rules completely independent from the UI and from any database-specific details.

### Data Access Layer — `DVLDDataAccessLayer`

Uses **ADO.NET** directly (`SqlConnection`, `SqlCommand`, `SqlDataReader`) to talk to SQL Server. Each class here is responsible for a specific table/entity and exposes static methods like `Add`, `Update`, `Delete`, `GetAllRecords`, `Find`.

Key classes:
- `PersonData`, `DriverData`, `UserData` → people, drivers, and system users
- `LicenseData`, `InternationalLicenseData` → local and international licenses
- `LocalDrivingLicenseAppData`, `ApplicationData` → license applications and their types
- `TestData`, `TestAppointmentData`, `TestTypesData` → tests and test appointments
- `LicenseClassesData`, `CountryData` → supporting data (license classes, countries)

### Business Logic Layer — `DVLDBussinessLayer`

Every entity here (like `clsPerson`, `clsDriver`, `clsLicense`) is represented as a class with properties, and internally supports two modes (`AddNew` / `Update`) so it knows whether the current change needs a new insert or an update to an existing record. These classes handle data validation and build relationships between entities (for example, `clsPerson` automatically pulls in the `clsCountry` matching the person's nationality).

Key classes:
- `clsPerson`, `clsDriver`, `clsUser` → people, drivers, system users
- `clsLicense`, `clsInternationalLicense`, `clsLicenseClasses` → local/international licenses and their classes
- `clsLocalDrivingLicenseApp`, `clsApplcation`, `clsApplicationTypes` → license applications and their types
- `clsTest`, `clsTestAppointment`, `clsTestTypes` → tests and test appointments
- `clsCountry` → country data

### Presentation Layer — `DVLDPresentationLayer`

Windows Forms screens organized into folders by function, styled with the **Guna.UI2.WinForms** library for a modern look instead of stock WinForms controls.

| Folder | Purpose |
|---|---|
| `Users/` | Login, user management, password change |
| `People/` | Registering people and viewing their data |
| `Driver/` | Driver list and all licenses tied to each driver |
| `Applications/` | Submitting applications and managing application/test types |
| `Test/` | Booking test appointments, recording results, viewing test details |
| `Licenses/` | Issuing a new license, renewals, damaged-license replacement, international licenses |

The main screen `frmMain` acts as a single MDI-style container that loads the other screens as child forms instead of opening each one in a separate window.

---

## 🚗 Core Workflow

1. **Register a person** (`People`) → personal data and national ID.
2. **Turn them into a driver** (`Driver`) → if they already hold a license or are applying for one.
3. **Submit an application** (`Application`) → based on the application type (new license, renewal, international, damaged replacement...).
4. **Book and record a test** (`Test` / `TestAppointment`) → the required tests before a license can be issued (e.g. theory, practical, vision test).
5. **Issue the license** (`License`) → once tests are passed, the license class and validity period are set.
6. **Manage the license afterward** → renewal, replacement for a lost/damaged license, or issuing an international license based on the local one.

Every step is tied to the user who performed it (`CreatedByUserID`) and timestamped, so there's full traceability of who did what and when.

---

## 🗄️ Database

The full SQL Server database is ready to go in `DataBase/CreateDB.sql`, containing these core tables:

`People`, `Users`, `Drivers`, `Applications`, `ApplicationTypes`, `LocalDrivingLicenseApplications`, `Licenses`, `InternationalLicenses`, `LicenseClasses`, `DetainedLicenses`, `Tests`, `TestTypes`, `TestAppointments`, `Countries`

---

## ⚙️ Tech Stack

| Technology | Purpose |
|---|---|
| C# / .NET Framework 4.8 | Development language and platform |
| Windows Forms | User interface |
| Guna.UI2.WinForms | Modern WinForms UI styling |
| ADO.NET (SqlClient) | Direct database communication |
| SQL Server | Database |
| 3-Tier Architecture | Overall design (Presentation / Business / Data Access) |

---

## ▶️ Running the project

1. Run `DataBase/CreateDB.sql` on your SQL Server instance to create the `DVLD` database with all its tables.
2. Update the connection string in:
   ```
   DVLDDataAccessLayer/clsDataAccessSettings.cs
   ```
   to match your server details (server, user, password).
3. Open `DVLD_Project.sln` in Visual Studio.
4. Set `DVLDPresentationLayer` as the Startup Project and run.

---

## 📌 Note

This project was built as a hands-on application of 3-Tier Architecture and Object-Oriented Programming principles in a realistic, moderately complex scenario, rather than a simplified theoretical example.

## 🔗 Links

[![linkedin](https://img.shields.io/badge/linkedin-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/mohamed-ezzeldin-789337256/)
