# Personal Library Management System

## Project Description
The Personal Library Management System is a C#
Windows Forms application that allows users to
organize and manage their personal book collection.
Users can add, view, update, and delete book records
stored in a SQL Server LocalDB database.

## System Features
- Add new book records
- View saved books
- Update existing book information
- Delete selected book records
- Input validation
- Database error handling
- Parameterized SQL queries

## Prerequisites
- Windows operating system
- Visual Studio with .NET Desktop Development workload
- .NET 10 SDK
- SQL Server LocalDB
- Microsoft.Data.SqlClient 8.0.0

## Database Setup
1. Open SQL Server Object Explorer in Visual Studio.
2. Connect to (localdb)\MSSQLLocalDB.
3. Open and execute setup.sql.
4. Verify that PortugalLibraryDB and the Books table
   have been created.

## Running the Application
1. Clone or download the repository.
2. Open Week4_CRUD.slnx in Visual Studio.
3. Restore the required NuGet packages.
4. Complete the database setup.
5. Build the solution.
6. Press F5 to run the application.

## Class Structure
- Book.cs - Represents a book record.
- BookRepository.cs - Handles CRUD database operations.
- DatabaseConnection.cs - Provides the database connection.
- Form1.cs - Handles user interaction and input validation.
- Program.cs - Starts the application.

## Data Validation
Book titles and authors are required and must not
exceed 100 characters. Ratings must be whole numbers
from 1 to 5. Update and delete operations require
a selected book record.

## Security
The system uses parameterized SQL queries, Windows
Integrated Security, and unique book IDs to target
database records. Only fictional records are used
for testing.

## Academic Purpose
National Teachers College
BS Information Technology
ITELEC2 - C# Language
Week 5: Milestone 1 - Midterm Preparation and Defense

## Release Notes — Version 1.0.1
- **Usability Enhancement (UAT-01):** Automatically resets input fields via `ClearFields()` after adding or updating a book record.
- **Regression & UAT Verified:** Confirmed PBKDF2 authentication, SQL Server LocalDB CRUD operations, quoted CSV export, and `%AppData%` logging.
```[cite: 2, 3]
