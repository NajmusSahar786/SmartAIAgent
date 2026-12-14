# SmartAIAgent – AI-Powered Employee Management Assistant

An AI-powered Employee Management Assistant built using **ASP.NET Core Web API, C#, Google Gemini, Entity Framework Core, and SQL Server**.

SmartAIAgent integrates a Large Language Model (LLM) with application-defined C# tools, allowing users to interact with employee data through natural language. It also demonstrates AI function calling, conversation sessions, and an explicit confirmation workflow for employee creation.

## Features

### AI Assistant with Google Gemini
- Integrated Google Gemini using the `Google.GenAI` SDK.
- Natural-language interaction through an ASP.NET Core Web API.
- AI agent capable of invoking application-defined C# functions.
- Conversation sessions to maintain context across multiple messages.

### Calculator Tools
The AI agent can execute calculator operations through C# methods:
- Addition
- Subtraction
- Multiplication
- Division
- Division-by-zero handling

### Employee Management Tools
Integrated with SQL Server using Entity Framework Core.

Supported employee operations:
- Retrieve all employees.
- Retrieve an employee by ID.
- Find employees by department.
- Find employees by minimum salary.
- Add a new employee through an explicit confirmation workflow.

### Employee Creation with Confirmation
Employee creation follows a controlled approval process:

1. The employee creation request is submitted.
2. The application creates a pending request.
3. The request details are returned for review.
4. The user explicitly confirms or rejects the request.
5. The employee is inserted into SQL Server only after confirmation.

This demonstrates an important AI application design principle: the AI can assist with actions, while the application controls execution.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Application development |
| ASP.NET Core Web API | REST API development |
| .NET 9 | Application framework |
| Google Gemini | Large Language Model |
| Google.GenAI | Gemini SDK |
| Microsoft Agent Framework | AI agent orchestration |
| Microsoft.Extensions.AI | AI abstraction and integration |
| Entity Framework Core | ORM and database access |
| SQL Server Express | Employee data storage |
| Swagger / OpenAPI | API documentation and testing |
| Dependency Injection | Service management |

## Project Structure

```text
SmartAIAgent/
│
├── Agents/
│   └── EmployeeAgent.cs
│
├── Controllers/
│   ├── ChatController.cs
│   └── EmployeeController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Models/
│   ├── Employee.cs
│   └── PendingEmployeeRequest.cs
│
├── Services/
│   └── PendingEmployeeService.cs
│
├── Tools/
│   ├── CalculatorTools.cs
│   └── EmployeeTools.cs
│
├── Program.cs
├── appsettings.json
└── SmartAIAgent.csproj
```

## Prerequisites

Before running the application, install:

- .NET 9 SDK
- Visual Studio 2022 or a compatible IDE
- SQL Server Express
- SQL Server Management Studio (SSMS)
- Google Gemini API key

## Configuration

### 1. Clone the repository

```bash
git clone https://github.com/NajmusSahar786/SmartAIAgent.git

cd SmartAIAgent
```

### 2. Configure the Gemini API key

Use .NET User Secrets to store the API key securely during local development.

```bash
dotnet user-secrets init

dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
```

### 3. Configure the SQL Server connection string

```bash
dotnet user-secrets set "ConnectionStrings:EmployeeDb" "Server=.\\SQLEXPRESS;Database=AIEmployeeManagementDb;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
```

Update the connection string according to your SQL Server configuration.

### 4. Database setup

The application uses the `AIEmployeeManagementDb` database and its `Employees` table.

Ensure the database and table exist before running the application.

Expected employee fields:

| Column | Type |
|---|---|
| Id | int (Identity) |
| Name | nvarchar(100) |
| Email | nvarchar(255) |
| Department | nvarchar(50) |
| Salary | decimal |

The email column has a unique index to prevent duplicate employee email addresses.

### 5. Restore packages and build

```bash
dotnet restore

dotnet build
```

### 6. Run the application

```bash
dotnet run
```

Open Swagger UI at the application URL shown in the terminal.

For the original local configuration, the URL is:

`https://localhost:7063`

## API Endpoints

### Chat API

**POST** `/api/chat`

Send a natural-language message to the AI assistant.

Example request:

```json
{
  "message": "Show me all employees",
  "conversationId": null
}
```

Example response:

```json
{
  "conversationId": "your-conversation-id",
  "userMessage": "Show me all employees",
  "assistantResponse": "Here are the employees..."
}
```

Pass the returned conversation ID in subsequent requests to continue the same conversation.

### Employee API

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/employee/request` | Create a pending employee request |
| POST | `/api/employee/confirm/{requestId}` | Confirm or reject employee creation |

#### Create an employee request

**POST** `/api/employee/request`

Request:

```json
{
  "name": "Arjun Mehta",
  "email": "arjun@company.com",
  "department": "Finance",
  "salary": 70000
}
```

The API returns a pending request ID. The employee is not inserted yet.

#### Confirm employee creation

**POST** `/api/employee/confirm/{requestId}`

Request:

```json
{
  "confirm": true
}
```

To reject the request:

```json
{
  "confirm": false
}
```

The application inserts the employee only after a successful confirmation.

## AI Tool Calling

The project demonstrates how an AI model can invoke application-defined C# methods.

Examples include:

- Calculator methods for mathematical operations.
- Employee retrieval methods for querying SQL Server.
- Employee management workflows controlled by ASP.NET Core APIs.

This approach connects natural-language requests with actual backend functionality.

## Learning Outcomes

This project demonstrates practical experience with:

- Building AI-powered applications using .NET.
- Integrating Google Gemini with ASP.NET Core.
- Implementing AI function calling with C#.
- Working with Microsoft Agent Framework.
- Managing conversation sessions.
- Creating reusable application tools.
- Integrating Entity Framework Core with SQL Server.
- Implementing asynchronous database operations.
- Designing explicit approval workflows for AI-assisted actions.
- Using dependency injection and configuration management.

## Current Limitations

This is a learning and portfolio project. The following production improvements are still recommended:

- Persistent conversation storage.
- Persistent pending approval requests.
- Authentication and authorization.
- Atomic, one-time approval handling.
- Enhanced input validation.
- Centralized exception handling and structured logging.
- Unit and integration testing.

## Future Enhancements

Potential improvements include:

- Employee update and deletion workflows with confirmation.
- Role-based access control.
- Persistent AI conversation history.
- Audit logging for AI-triggered operations.
- Better observability and error handling.
- Automated testing and CI/CD integration.

## Author

**Najmus Sahar**

GitHub: [@NajmusSahar786](https://github.com/NajmusSahar786)

---

If you find this project useful, feel free to explore the repository and share your feedback.

**Built with C#, ASP.NET Core, Google Gemini, and SQL Server.**
