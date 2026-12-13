# Student Management System (CRUD with DataGridView)

A C# Windows Forms desktop application that performs **CRUD** (Create, Read, Update, Delete) operations on a SQL Server database and displays the data in a **DataGridView**. Built as the OOP2 Individual Assignment.

## Features

- ➕ **Add** a new student
- 📋 **View** all students in a DataGridView (loaded automatically when the app starts)
- ✏️ **Update** a student: click a row, edit the fields, press Update
- 🗑️ **Delete** a student, with a confirmation prompt
- 🧹 **Clear** the input fields
- ✅ **Input validation:** Name is required, and Email must contain "@"
- 🛡️ **Parameterized SQL queries** to prevent SQL injection
- ⚠️ **Error handling** with friendly message boxes

## Screenshots

### Main form
![Main form](screenshots/main.png)

### Adding a student
![Add student](screenshots/add.png)

### Updating a student
![Update student](screenshots/update.png)

### Deleting a student
![Delete student](screenshots/delete.png)

### Testing
![Test if it works without a name](screenshots/testing.png)

## Technologies Used

| Category | Technology |
|----------|------------|
| Language | C# |
| Framework | .NET Framework 4.8, Windows Forms |
| Database | Microsoft SQL Server (Express) |
| Data access | ADO.NET (`System.Data.SqlClient`) |
| IDE | Visual Studio 2022 |
| Database tool | SQL Server Management Studio (SSMS) |

## Database Schema

Database name: **StudentDB**. The full script is in [schema.sql](schema.sql).

**Table: `Students`**

| Column | Type | Notes |
|--------|------|-------|
| Id | INT | Primary key, auto-increment (IDENTITY) |
| Name | NVARCHAR(100) | Required (NOT NULL) |
| Email | NVARCHAR(100) | Optional |
| Phone | NVARCHAR(20) | Optional |
| Department | NVARCHAR(50) | Optional |

## OOP Design

The project separates responsibilities into classes instead of putting everything in the form:

| Class | Responsibility |
|-------|----------------|
| `Student` | **Model.** Holds the data of one student (Id, Name, Email, Phone, Department) using properties (encapsulation). |
| `StudentRepository` | **Data access.** Contains all database code: `GetAll()`, `Add()`, `Update()`, `Delete()`. |
| `Form1` | **User interface.** Handles button clicks, validation and displaying data in the DataGridView. It talks to the database only through `StudentRepository`. |

## Getting Started

### Requirements
- Windows
- Visual Studio 2022 (with the ".NET desktop development" workload)
- SQL Server (Express) and SQL Server Management Studio

### Steps

1. **Clone the repository**
   ```
   git clone https://github.com/tahmid-18/StudentCRUD-OOP2-P-.git
   ```
2. **Create the database.** Open `schema.sql` in SSMS and click **Execute**. This creates the `StudentDB` database, the `Students` table and two sample rows.
3. **Open the project.** Open `StudentCRUD.slnx` in Visual Studio 2022. (If your Visual Studio cannot open `.slnx`, open `StudentCRUD.csproj` directly.)
4. **Set your server name.** In `StudentRepository.cs`, change the server name in the connection string to match your SQL Server instance:
   ```csharp
   Data Source=localhost\SQLEXPRESS03;Initial Catalog=StudentDB;Integrated Security=True;TrustServerCertificate=True
   ```
5. **Run** the app by pressing **F5**.

## How to Use

1. **Add:** type a name (required), email, phone and department, then click **Add**.
2. **Update:** click a row in the table. Its data appears in the text boxes. Edit it and click **Update**.
3. **Delete:** click a row, click **Delete**, and confirm with **Yes**.
4. **Clear:** click **Clear** to empty the text boxes and deselect the row.

## Notes

- This is an academic project assignment designed for a single user on a local database.
- The connection string is stored directly in the code to keep the project simple.

## Author

**Tahmid**
Student ID: 24-59224-3
Course: OOP2[P]

