# LittlePages
# 🎀 LittlePages – Digital Scrapbook

A soft, aesthetic digital scrapbook built using **ASP.NET Core MVC**, where you can save, organise, and revisit your favourite memories.

LittlePages provides a simple and personal space to preserve little moments that deserve to be remembered. ♡

---

## 🌷 About the Project

LittlePages is a web-based digital scrapbook that allows users to create and manage their personal memories.

Users can add a memory with a title, description, date, mood, and optional image URL. They can also edit existing memories or delete memories they no longer wish to keep.

The project combines CRUD operations, database management, and a soft pink scrapbook-inspired user interface.

## ✨ Features

- **Add Memories:** Create memories with a title, description, date, mood, and optional image URL.
- **View Memories:** Display all saved memories in a scrapbook-style card layout.
- **Edit Memories:** Update the details of existing memories.
- **Delete Memories:** Remove memories with a confirmation page.
- **Image Support:** Display images using image URLs.
- **Navigation Bar:** Easily access the Memories section from the website navigation.
- **Form Validation:** Validate required fields before saving memories.
- **Responsive Styling:** A soft, aesthetic interface designed with CSS and Bootstrap.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core MVC | Web application framework |
| Razor Views | Dynamic webpage rendering |
| Entity Framework Core | Database operations |
| SQL Server LocalDB | Database storage |
| HTML5 | Webpage structure |
| CSS3 | Styling and design |
| Bootstrap | Responsive layout and components |
| Visual Studio | Development environment |

## 🗂️ Project Structure

```text
LittlePages/
│
├── Controllers/
│   ├── HomeController.cs
│   └── MemoriesController.cs
│
├── Models/
│   ├── Memory.cs
│   └── ApplicationDbContext.cs
│
├── Views/
│   ├── Home/
│   ├── Memories/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   └── Delete.cshtml
│   │
│   └── Shared/
│       └── _Layout.cshtml
│
├── wwwroot/
│   └── css/
│       └── site.css
│
├── appsettings.json
├── Program.cs
└── README.md
```

## ⚙️ Installation and Setup

Follow these steps to run LittlePages locally.

### Prerequisites

- Visual Studio
- .NET 10 SDK
- SQL Server LocalDB
- Entity Framework Core Tools

### Step 1: Clone the Repository

```bash
git clone https://github.com/YOUR-USERNAME/LittlePages.git
```

Replace `YOUR-USERNAME` with your GitHub username.

### Step 2: Open the Project

Open the `LittlePages.sln` solution file in Visual Studio.

### Step 3: Configure the Database

The project uses SQL Server LocalDB.

Check the connection string in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=LittlePagesDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### Step 4: Apply Database Migrations

Open **Tools → NuGet Package Manager → Package Manager Console**.

Run:

```powershell
Update-Database
```

### Step 5: Run the Application

Press `Ctrl + F5` or click the green Run button in Visual Studio.

The application will open in your browser.

## 🧠 Concepts Implemented

This project demonstrates practical implementation of:

- Model-View-Controller (MVC) architecture
- CRUD operations (Create, Read, Update, Delete)
- Entity Framework Core
- Database connectivity using SQL Server
- Data annotations and model validation
- Razor syntax and tag helpers
- HTTP GET and POST requests
- Dependency Injection
- Routing and navigation

## 🚀 Future Enhancements

Some features planned for future development:

- Favourite memories
- Search and filter memories
- Memory of the Day
- Direct image uploads
- User authentication and personal accounts
- Memory categories and tags

## 🎀 Project Theme

**Design Style:** Soft Coquette

**Theme:** Pink, delicate details, hearts, and scrapbook-inspired cards.

**Project Name:** LittlePages – Digital Scrapbook

---

*Every little moment deserves a page of its own. ♡*
