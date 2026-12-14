
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartAIAgent.Models;
using SmartAIAgent.Services;
using SmartAIAgent.Tools;

namespace SmartAIAgent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly PendingEmployeeService _pendingService;
        private readonly EmployeeTools _employeeTools;

        public EmployeeController(
            PendingEmployeeService pendingService,
            EmployeeTools employeeTools)
        {
            _pendingService = pendingService;
            _employeeTools = employeeTools;
        }

        // Step 1: Create a pending employee request
        [HttpPost("request")]
        public IActionResult CreateRequest(
            [FromBody] CreateEmployeeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Department))
            {
                return BadRequest(
                    "Name, email and department are required.");
            }

            if (request.Salary < 0)
            {
                return BadRequest("Salary cannot be negative.");
            }

            var pendingRequest = _pendingService.CreateRequest(
                request.Name,
                request.Email,
                request.Department,
                request.Salary);

            return Ok(new
            {
                Message = "Employee creation request created. Confirmation is required.",
                RequestId = pendingRequest.RequestId,
                EmployeeDetails = pendingRequest
            });
        }

        // Step 2: Confirm or reject employee creation
        [HttpPost("confirm/{requestId}")]
        public async Task<IActionResult> ConfirmRequest(
            string requestId,
            [FromBody] ConfirmEmployeeRequest request)
        {
            var pendingRequest =
                _pendingService.GetRequest(requestId);

            if (pendingRequest == null)
            {
                return NotFound("Pending employee request not found.");
            }

            if (!request.Confirm)
            {
                _pendingService.RemoveRequest(requestId);

                return Ok(new
                {
                    Message = "Employee creation request rejected."
                });
            }

            try
            {
                var employee = await _employeeTools.AddEmployee(
                    pendingRequest.Name,
                    pendingRequest.Email,
                    pendingRequest.Department,
                    pendingRequest.Salary);

                _pendingService.RemoveRequest(requestId);

                return Ok(new
                {
                    Message = "Employee created successfully.",
                    Employee = employee
                });
            }
            catch (DbUpdateException)
            {
                return Conflict(
                    "Employee could not be created. The email may already exist.");
            }
        }
    }

    public class CreateEmployeeRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public decimal Salary { get; set; }
    }

    public class ConfirmEmployeeRequest
    {
        public bool Confirm { get; set; }
    }
}
