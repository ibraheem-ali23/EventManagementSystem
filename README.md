# Event Management System
## ASP.NET Core MVC | Entity Framework Core | SQL Server | Bootstrap 5

---

## 📋 OVERVIEW

A complete Event Management System with:
- **Admin side** — Full CRUD for Events, Users, Registrations
- **User side** — Browse events, register, manage your registrations

---

## ⚙️ REQUIREMENTS

- Visual Studio 2022 (Community or higher)
- .NET 8.0 SDK — https://dotnet.microsoft.com/download
- SQL Server (LocalDB is included with Visual Studio)
- Git (optional)

---

## 🚀 STEPS TO RUN THE PROJECT

### Step 1 — Open the Solution
1. Extract the ZIP file to any folder
2. Open **Visual Studio 2022**
3. Click **File → Open → Project/Solution**
4. Select `EventManagementSystem.sln`

---

### Step 2 — Set the Connection String (if needed)
Open `EventManagementSystem/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EventManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

> **LocalDB** is the default and works with Visual Studio out of the box.
> If using SQL Server Express, change to:
> `"Server=.\\SQLEXPRESS;Database=EventManagementDb;Trusted_Connection=True;"`

---

### Step 3 — Create the Database

#### Option A: Automatic (Recommended)
The application **automatically runs migrations and seeds sample data** on startup.
Just run the app and the database will be created!

#### Option B: Manual via Package Manager Console
In Visual Studio:
1. Go to **Tools → NuGet Package Manager → Package Manager Console**
2. Run:
```powershell
Update-Database
```

#### Option C: Manual via .NET CLI
Open terminal in the project folder:
```bash
dotnet ef database update
```

---

### Step 4 — Build & Run
1. Press **F5** (Debug) or **Ctrl+F5** (Without Debug)
2. The browser will open automatically
3. The database is created and seeded with sample events on first run

---

## 🔐 LOGIN CREDENTIALS

### Admin Account (Fixed)
| Field    | Value           |
|----------|-----------------|
| Email    | admin@test.com  |
| Password | 123456          |

### Sample User Account (Seeded)
| Field    | Value              |
|----------|--------------------|
| Email    | john@example.com   |
| Password | 123456             |

> You can also register new user accounts via the Register page.

---

## 🗂️ PROJECT STRUCTURE

```
EventManagementSystem/
├── EventManagementSystem.sln
└── EventManagementSystem/
    ├── Controllers/
    │   ├── HomeController.cs          ← Home page
    │   ├── AccountController.cs       ← Login / Register / Profile / Logout
    │   ├── EventController.cs         ← Admin: Full CRUD for Events
    │   ├── PublicEventsController.cs  ← Users: Browse & View Events
    │   ├── RegistrationController.cs  ← Register for events / My Events / Admin view
    │   └── UserController.cs          ← Admin: Full CRUD for Users
    ├── Data/
    │   ├── AppDbContext.cs            ← EF Core DbContext
    │   ├── DbInitializer.cs           ← Seeds sample data on startup
    │   └── Migrations/               ← EF Core migration files
    ├── Models/
    │   ├── Event.cs
    │   ├── User.cs
    │   ├── Registration.cs
    │   └── ViewModels/
    │       ├── LoginViewModel.cs
    │       └── RegisterViewModel.cs
    ├── Views/
    │   ├── Shared/
    │   │   ├── _Layout.cshtml         ← Main layout with navbar
    │   │   └── _ValidationScriptsPartial.cshtml
    │   ├── Home/
    │   │   ├── Index.cshtml           ← Landing page with stats & upcoming events
    │   │   └── Error.cshtml
    │   ├── Account/
    │   │   ├── Login.cshtml
    │   │   ├── Register.cshtml
    │   │   └── Profile.cshtml
    │   ├── Event/                     ← Admin Event CRUD views
    │   │   ├── Index.cshtml
    │   │   ├── Create.cshtml
    │   │   ├── Edit.cshtml
    │   │   ├── Details.cshtml
    │   │   └── Delete.cshtml
    │   ├── PublicEvents/              ← User-facing event views
    │   │   ├── Index.cshtml           ← Event cards
    │   │   └── Details.cshtml         ← Event detail + register button
    │   ├── Registration/
    │   │   ├── MyEvents.cshtml        ← User's registered events
    │   │   └── AdminIndex.cshtml      ← Admin: all registrations table
    │   └── User/                      ← Admin User CRUD views
    │       ├── Index.cshtml
    │       ├── Details.cshtml
    │       ├── Edit.cshtml
    │       └── Delete.cshtml
    ├── Program.cs
    └── appsettings.json
```

---

## ✅ TESTING ALL CRUD OPERATIONS

### 🔴 Admin CRUD — Events
1. Login as **admin@test.com / 123456**
2. Click **Admin → Manage Events**
3. **Create:** Click "Create New Event" → Fill form → Submit
4. **Read:** View the events table; click "View" (eye icon) for details
5. **Update:** Click "Edit" (pencil icon) → Modify → Save Changes
6. **Delete:** Click "Delete" (trash icon) → Confirm deletion

### 🔴 Admin CRUD — Users
1. Login as admin
2. Click **Admin → Manage Users**
3. **Read:** View users list with registration counts
4. **Update:** Click "Edit" → Modify name/email/password → Save
5. **Delete:** Click "Delete" → Confirm

### 🔴 Admin CRUD — Registrations
1. Click **Admin → All Registrations**
2. **Read:** See all registrations with user + event info
3. **Delete:** Click trash icon to remove a registration

### 🔵 User CRUD — Registrations
1. Register a new account or login as **john@example.com / 123456**
2. Click **Events** → Browse event cards
3. **Create:** Click "View Details & Register" → Click "Register for Event"
4. **Read:** Click **My Events** in navbar to see your registrations
5. **Delete (Cancel):** In My Events, click "Cancel" on any upcoming event

### 🔵 User CRUD — Profile
1. Login as a user
2. Click your name in navbar → **My Profile**
3. **Update:** Change name/email → Save Changes

---

## 🛡️ BUSINESS RULES ENFORCED

| Rule | Where |
|------|-------|
| Only admin can Create/Edit/Delete events | EventController checks `IsAdmin()` |
| Users cannot access admin pages | All admin controllers redirect to Login |
| No duplicate event registrations | DB unique index + code check |
| Admin email cannot be registered | AccountController prevents it |
| Cascade delete: deleting event removes its registrations | EF Core + controller logic |
| Cascade delete: deleting user removes their registrations | EF Core + controller logic |

---

## 🎨 NAVIGATION

**Logged Out:**
`Home | Events | Login | Register`

**Logged In (User):**
`Home | Events | My Events | [Name Dropdown: Profile, Logout]`

**Logged In (Admin):**
`Home | Events | Admin Dropdown [Manage Events, Manage Users, All Registrations] | [Admin Dropdown: Logout]`

---

## 🐛 TROUBLESHOOTING

**"Cannot connect to database"**
- Ensure SQL Server LocalDB is installed (comes with Visual Studio)
- Check the connection string in `appsettings.json`
- Try: `sqllocaldb start MSSQLLocalDB` in a command prompt

**"Table doesn't exist" error**
- Run `Update-Database` in Package Manager Console

**Build errors**
- Right-click solution → Restore NuGet Packages
- Clean solution → Rebuild solution

**Session not working**
- Ensure `app.UseSession()` is in Program.cs (it is — don't remove it)

---

## 📦 SAMPLE DATA (Auto-Seeded on First Run)

The app seeds 6 sample events and 1 sample user automatically:

**Events:**
1. Tech Conference 2025 (in 15 days)
2. Web Development Workshop (in 7 days)
3. Startup Networking Night (in 30 days)
4. Database Design Masterclass (in 45 days)
5. UI/UX Design Sprint (in 20 days)
6. Past Event: Intro to Cloud (10 days ago)

**User:** john@example.com / 123456
