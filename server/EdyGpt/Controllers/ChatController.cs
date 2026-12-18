using EdyGpt.Models;
using EdyGpt.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EdyGpt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private const int MaxMessageLength = 2000;
        private readonly IChatService _chatService;
        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task<ActionResult<ChatResponse>> Post(ChatRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return Problem(title: "Message is empty.", statusCode: StatusCodes.Status400BadRequest);
            }

            if (request.Message.Length > MaxMessageLength)
            {
                return Problem(title: $"Message is longer than {MaxMessageLength} characters.", statusCode: StatusCodes.Status400BadRequest);
            }

            string? reply = await _chatService.GetReplyAsync(request.Message, cancellationToken);
            if (reply == null)
            {
                return Problem(title: "The AI couldn't answer right now. Please try again.", statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            return Ok(new ChatResponse(reply));
        }
    }
}
