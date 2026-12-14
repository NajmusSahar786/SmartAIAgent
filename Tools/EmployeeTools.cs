using Microsoft.EntityFrameworkCore;
using SmartAIAgent.Data;
using SmartAIAgent.Models;
using System.ComponentModel;

namespace SmartAIAgent.Tools
{
    public class EmployeeTools
    {
        private readonly IDbContextFactory<ApplicationDbContext>
            _contextFactory;

        public EmployeeTools(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        [Description("Gets all employees from the database.")]
        public async Task<List<Employee>> GetAllEmployees()
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            return await context.Employees
                .AsNoTracking()
                .ToListAsync();
        }

        [Description("Gets an employee by their employee ID.")]
        public async Task<Employee?> GetEmployeeById(int id)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            return await context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        [Description("Gets employees whose salary is greater than or equal to the specified amount.")]
        public async Task<List<Employee>> GetEmployeesByMinimumSalary(
    decimal minimumSalary)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            return await context.Employees
                .AsNoTracking()
                .Where(e => e.Salary >= minimumSalary)
                .ToListAsync();
        }

        [Description("Gets all employees belonging to a specific department.")]
        public async Task<List<Employee>> GetEmployeesByDepartment(
    string department)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            return await context.Employees
                .AsNoTracking()
                .Where(e => e.Department.ToLower() == department.ToLower())
                .ToListAsync();
        }


        [Description("Adds a new employee to the database using their name, email, department, and salary.")]
        public async Task<Employee> AddEmployee(
    string name,
    string email,
    string department,
    decimal salary)
        {
            await using var context =
                await _contextFactory.CreateDbContextAsync();

            var employee = new Employee
            {
                Name = name,
                Email = email,
                Department = department,
                Salary = salary
            };

            context.Employees.Add(employee);

            await context.SaveChangesAsync();

            return employee;
        }

    }


}