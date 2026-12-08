# ToDoApp

ToDoApp is a task management web application built with ASP.NET Core MVC. It allows users to create, manage, and track their tasks in one place.

The application provides basic task management features, including searching, filtering, sorting, and pagination, along with an overview of task statistics.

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

## Screenshots

### Main Page

![Main Page](Screenshots/main-page.png)

The main page displays all tasks in a table, with options to search, filter, sort, and manage tasks. The statistics panel provides an overview of all tasks and their current statuses.

### Search

![Search](Screenshots/search.png)

Users can search for tasks by title or description. The task list updates to display only matching results.

### Filtering

![Filtering](Screenshots/filtering.png)

Users can filter tasks by status: Pending, In Progress, or Completed. The application also allows users to reset all active filters.

### Sorting and Pagination

![Sorting and Pagination](Screenshots/sorting-pagination.png)

The task list supports sorting by title, description, creation date, deadline, status, and priority. Pagination divides the task list into pages, displaying 10 tasks per page.

### Creating and Editing Tasks

![Editing a Task](Screenshots/edit-task.png)

Users can create new tasks and edit existing ones by updating their title, description, status, priority, and deadline.

### Deleting Tasks

![Delete Confirmation](Screenshots/delete-confirmation.png)

The application supports deleting individual tasks and removing all completed tasks at once. Confirmation dialogs help prevent accidental deletions.


## Getting Started

### Prerequisites

Before running the application, make sure you have:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)

You can use Visual Studio 2022, Visual Studio Code, or another editor that supports .NET development.

## Installation and Setup

**1. Clone the repository**

```bash
git clone https://github.com/AlsuSharapova/ToDoApp.git
```

Navigate to the project directory:

```bash
cd ToDoApp/ToDoApp
```

**2. Restore dependencies**

```bash
dotnet restore
```

This command restores all required NuGet packages specified in the project file.

**3. Configure the database connection**

The application uses SQL Server to store task data. User Secrets are used to store the database connection string locally, keeping sensitive credentials out of the repository.

Choose one of the following connection string formats depending on your SQL Server authentication method.

**SQL Server Authentication:**

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=ToDoAppDb;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
```

**Windows Authentication:**

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=ToDoAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

Replace `YOUR_SERVER` with your SQL Server instance name. For SQL Server Authentication, also replace `YOUR_USERNAME` and `YOUR_PASSWORD` with your login credentials.

For example, the server name could be `localhost` or `localhost\SQLEXPRESS`, depending on your SQL Server configuration.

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
