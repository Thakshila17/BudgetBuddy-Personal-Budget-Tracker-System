# BudgetBuddy – Personal Finance Manager

BudgetBuddy is a C# Windows Forms desktop application designed to help users manage their personal finances. It provides a centralized platform for tracking income, expenses, and savings, viewing financial summaries, and monitoring spending activities.

## Features

- **User Registration and Login** – Allows users to create accounts and securely access the application.
- **Income Management** – Add, view, and delete income records.
- **Expense Management** – Add, view, and delete expense records.
- **Savings Management** – Track savings and organize them by category.
- **Financial Summaries** – View daily and monthly income and expense summaries.
- **Spending Reports** – Review monthly and yearly spending reports.
- **Admin Dashboard** – Provides administrative features for managing users and categories.
- **User Management** – Allows the administrator to manage registered user accounts.
- **Category Management** – Add, view, and delete categories for organizing financial records.

## Technologies Used

- C#
- .NET 8
- Windows Forms
- SQLite
- Visual Studio 2022

## Database

- Uses SQLite for local data storage.
- Automatically creates the database and required tables when the application runs for the first time.
- Stores user-related financial records separately using user account IDs.

## Security

- Uses PBKDF2 password hashing with SHA-256 to protect user passwords.
- Associates financial records with individual user accounts.

## Getting Started

### Prerequisites

- Windows operating system
- Visual Studio 2022
- .NET 8 SDK

### Installation

1. Download or clone this repository.
2. If you downloaded the repository as a ZIP file, locate the downloaded ZIP file.
3. Right-click the ZIP file and select **Properties**.
4. Under the General tab, find the Security section. If the **Unblock** checkbox is available, select it.
5. Click **Apply**, then **OK**.
6. Extract the ZIP file.
7. Open `Budget_Tracker.sln` in Visual Studio 2022.
8. Allow Visual Studio to restore the required NuGet packages.
9. Build the solution.
10. Run the application using Visual Studio.

**Note:** The SQLite database is created automatically when the application runs for the first time. No separate database download is required.

## Project Type

C# Windows Forms Desktop Application

## Author

**Thakshila Maduwanthi**
