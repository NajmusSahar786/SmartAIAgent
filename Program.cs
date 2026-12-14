
using Google.GenAI;
using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.OpenApi.Models;
using SmartAIAgent.Data;
using SmartAIAgent.Services;
using SmartAIAgent.Tools;

var builder = WebApplication.CreateBuilder(args);

// 1. Configure SQL Server connection
var connectionString =
    builder.Configuration.GetConnectionString("EmployeeDb");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Employee database connection string is missing.");
}

// 2. Register DbContext Factory
builder.Services.AddDbContextFactory<ApplicationDbContext>(
    options => options.UseSqlServer(connectionString));

// 3. Register EmployeeTools
builder.Services.AddSingleton<EmployeeTools>(sp =>
    new EmployeeTools(
        sp.GetRequiredService<
            IDbContextFactory<ApplicationDbContext>>()));

// 4. Register PendingEmployeeService
builder.Services.AddSingleton<PendingEmployeeService>();

// 4. Register Controllers
builder.Services.AddControllers();

// 5. Configure Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SmartAIAgent API",
        Version = "v1",
        Description = "AI Agent API with Calculator and Employee Database Tools"
    });
});

// 6. Read Gemini API Key from User Secrets
var apiKey = builder.Configuration["Gemini:ApiKey"];

if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException(
        "Gemini API key is missing. Configure Gemini:ApiKey.");
}

// 7. Configure Gemini Client
var geminiClient = new Client(apiKey: apiKey);

var chatClient = geminiClient
    .AsIChatClient("gemini-3.5-flash-lite");

// 8. Register AI Agent using Dependency Injection
builder.Services.AddSingleton<AIAgent>(sp =>
{
    var employeeTools =
        sp.GetRequiredService<EmployeeTools>();

    return chatClient.AsAIAgent(
        instructions: """
        You are a helpful AI assistant.

        CALCULATOR TOOLS:

        You have access to:
        - Add
        - Subtract
        - Multiply
        - Divide

        Use calculator tools whenever users ask for mathematical calculations.
        Never invent calculation results.
        Division by zero is not allowed.

        EMPLOYEE DATABASE TOOLS:

        You have access to:
        1. GetAllEmployees
        2. GetEmployeeById
        3. GetEmployeesByDepartment
        4. GetEmployeesByMinimumSalary

        Use GetAllEmployees when users ask for all employees.

        Use GetEmployeeById when users ask about a specific employee ID.

        Use GetEmployeesByDepartment when users ask about employees
        belonging to a particular department.

        Use GetEmployeesByMinimumSalary when users ask about employees
        earning at least a specified salary.

        Always retrieve actual employee information from SQL Server.

        Never invent employee names, IDs, departments, emails, or salaries.

        If an employee is not found, clearly say so.

       

        """,
        name: "SmartAssistant",
        tools:
        [
            // Calculator tools
            AIFunctionFactory.Create(CalculatorTools.Add),
            AIFunctionFactory.Create(CalculatorTools.Multiply),
            AIFunctionFactory.Create(CalculatorTools.Subtract),
            AIFunctionFactory.Create(CalculatorTools.Divide),

            // Employee database tools
            AIFunctionFactory.Create(employeeTools.GetAllEmployees),
            AIFunctionFactory.Create(employeeTools.GetEmployeeById),
            AIFunctionFactory.Create(employeeTools.GetEmployeesByDepartment),
            AIFunctionFactory.Create(employeeTools.GetEmployeesByMinimumSalary)
            
            ]
    );
});

// 9. Build Application
var app = builder.Build();

// 10. Configure Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "SmartAIAgent v1");

        options.RoutePrefix = string.Empty;
    });
}

// 11. Configure HTTP Pipeline
app.UseHttpsRedirection();

app.UseAuthorization();

// 12. Map Controllers
app.MapControllers();

// 13. Start Application
app.Run();
