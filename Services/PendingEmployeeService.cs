using SmartAIAgent.Models;
using System.Collections.Concurrent;

namespace SmartAIAgent.Services
{
    public class PendingEmployeeService
    {
        private readonly ConcurrentDictionary<string, PendingEmployeeRequest>
            _requests = new();

        public PendingEmployeeRequest CreateRequest(
            string name,
            string email,
            string department,
            decimal salary)
        {
            var request = new PendingEmployeeRequest
            {
                Name = name,
                Email = email,
                Department = department,
                Salary = salary
            };

            _requests.TryAdd(request.RequestId, request);

            return request;
        }

        public PendingEmployeeRequest? GetRequest(string requestId)
        {
            _requests.TryGetValue(requestId, out var request);

            return request;
        }

        public bool RemoveRequest(string requestId)
        {
            return _requests.TryRemove(requestId, out _);
        }
    }
}