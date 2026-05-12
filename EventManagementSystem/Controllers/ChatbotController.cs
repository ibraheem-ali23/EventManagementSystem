using EventManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventManagementSystem.Controllers
{
    public class ChatbotController : Controller
    {
        private readonly ChatbotService _chatbot;

        public ChatbotController(ChatbotService chatbot)
        {
            _chatbot = chatbot;
        }

        // POST: /Chatbot/Message
        [HttpPost]
        public async Task<IActionResult> Message([FromBody] ChatMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
                return BadRequest(new { error = "Message cannot be empty." });

            var userId = HttpContext.Session.GetInt32("UserId");
            var response = await _chatbot.GetResponseAsync(userId, request.Message);

            return Json(new
            {
                message = response.Message,
                quickReplies = response.QuickReplies
            });
        }
    }

    public class ChatMessageRequest
    {
        public string Message { get; set; } = string.Empty;
    }
}
