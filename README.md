# ToDoApp

ToDoApp is a task management web application built with ASP.NET Core MVC. It allows users to create, manage, and track their tasks in one place.

The application provides basic task management features, including searching, filtering, sorting, and pagination, along with an overview of task statistics.

## Screenshots

### Main Page

<img width="1901" height="862" alt="image" src="https://github.com/user-attachments/assets/0cad7a5e-5236-4b68-ba6f-c71e7f09cdf1" />

The main page displays all tasks in a table, with options to search, filter, sort, and manage tasks. The statistics panel provides an overview of all tasks and their current statuses.

### Search

<img width="1917" height="383" alt="image" src="https://github.com/user-attachments/assets/81e787cb-b396-422b-b2b9-695443e8cb85" />


Users can search for tasks by title or description. The task list updates to display only matching results.

### Filtering

<img width="1917" height="513" alt="image" src="https://github.com/user-attachments/assets/2ce03284-0681-4060-a579-b5f31273bcb4" />


Users can filter tasks by status: Pending, In Progress, or Completed. The application also allows users to reset all active filters.

### Sorting and Pagination

<img width="1897" height="865" alt="image" src="https://github.com/user-attachments/assets/a3fbaab6-cd42-4c4b-9d38-7907822ab425" />


The task list supports sorting by title, description, creation date, deadline, status, and priority. Pagination divides the task list into pages, displaying 10 tasks per page.

### Creating and Editing Tasks

<img width="1917" height="837" alt="image" src="https://github.com/user-attachments/assets/7b50cd0b-cfe4-4cac-86a7-b81746ec21f6" />


Users can create new tasks and edit existing ones by updating their title, description, status, priority, and deadline.

### Deleting Tasks

<img width="1917" height="865" alt="image" src="https://github.com/user-attachments/assets/991d6015-9431-4298-960e-c00b8d9fe7e8" />


The application supports deleting individual tasks and removing all completed tasks at once. Confirmation dialogs help prevent accidental deletion.

## Features

- Create, edit, and delete tasks.
- Assign a status and priority to each task.
- Set deadlines for tasks.
- Search tasks by title and description.
- Filter tasks by status.
- Sort tasks by different columns.
- Navigate through paginated task lists.
- View task statistics.
- Delete all completed tasks at once.
- Reset search and filters.

## Technologies

- C#
- ASP.NET Core MVC
- Entity Framework Core
- Microsoft SQL Server
- Bootstrap

## Getting Started

### Prerequisites

Before running the application, make sure you have:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

You can use Visual Studio 2022, Visual Studio Code, or another editor that supports .NET development.

### Installation and Setup

**1. Clone the repository**

```bash
git clone https://github.com/AlsuSharapova/ToDoApp.git
```

Navigate to the project directory:

```bash
cd ToDoApp
```

**2. Restore dependencies**

```bash
dotnet restore
```

Required NuGet packages will be restored automatically.

**3. Configure the database connection**

The application uses User Secrets to store the database connection string locally.

Initialize User Secrets:

```bash
dotnet user-secrets init
```

Add your SQL Server connection string:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=ToDoAppDb;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
```

Replace `YOUR_SERVER`, `YOUR_USERNAME`, and `YOUR_PASSWORD` with your SQL Server instance name and login credentials.

For example, it could be `localhost` or `localhost\SQLEXPRESS`, depending on your SQL Server configuration.

**4. Apply database migrations**

Install the Entity Framework Core CLI tool if it is not already installed:

```bash
dotnet tool install --global dotnet-ef --version 8.0.0
```

Apply the existing migrations to create the database and its tables:

```bash
dotnet ef database update
```

**5. Run the application**

```bash
dotnet run
```

Open the local URL displayed in the terminal to access the application.

## Author

**Alsu Sharapova**

GitHub: [AlsuSharapova](https://github.com/AlsuSharapova)
