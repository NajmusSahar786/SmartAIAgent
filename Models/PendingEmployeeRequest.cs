namespace SmartAIAgent.Models
{
    public class PendingEmployeeRequest
    {
        public string RequestId { get; set; } =
            Guid.NewGuid().ToString();

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public decimal Salary { get; set; }

        public bool IsConfirmed { get; set; }

        public DateTime CreatedAt { get; set; } =
            DateTime.UtcNow;
    }
}
