
using Microsoft.AspNetCore.Mvc;
using Microsoft.Agents.AI;
using System.Collections.Concurrent;

namespace SmartAIAgent.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly AIAgent _agent;

        // Temporary in-memory conversation storage
        private static readonly ConcurrentDictionary<string, AgentSession>
            Sessions = new();

        public ChatController(AIAgent agent)
        {
            _agent = agent;
        }

        [HttpPost]
        public async Task<IActionResult> Chat(
            [FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message is required.");
            }

            // Create a conversation ID for a new conversation
            string conversationId =
                string.IsNullOrWhiteSpace(request.ConversationId)
                    ? Guid.NewGuid().ToString()
                    : request.ConversationId;

            // Get existing session or create a new one
            if (!Sessions.TryGetValue(conversationId, out var session))
            {
                session = await _agent.CreateSessionAsync();

                session = Sessions.GetOrAdd(conversationId, session);
            }

            // Run the agent using the same conversation session
            var response = await _agent.RunAsync(
                request.Message,
                session);

            return Ok(new
            {
                ConversationId = conversationId,
                UserMessage = request.Message,
                AssistantResponse = response.Text
            });
        }
    }

    public class ChatRequest
    {
        public string Message { get; set; } = string.Empty;

        public string? ConversationId { get; set; }
    }
}
