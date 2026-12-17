using EdyGpt.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EdyGpt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private const int MaxMessageLength = 2000;

        [HttpPost]
        public ActionResult<ChatResponse> Post (ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return Problem(title: "Message is empty.", statusCode: StatusCodes.Status400BadRequest);
            }

            if (request.Message.Length > MaxMessageLength)
            {
                return Problem(title: $"Message is longer than {MaxMessageLength} characters.", statusCode: StatusCodes.Status400BadRequest);
            }

            ChatResponse response = new ChatResponse("You said: " + request.Message);
            return Ok(response);
        }

    }
}
