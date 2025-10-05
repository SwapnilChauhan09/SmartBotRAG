using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBotRAG.Api.Application.Services;
using System.ComponentModel.DataAnnotations;

namespace SmartBotRAG.Api.Host.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly RagService _rag;
        public ChatController(RagService rag) { _rag = rag; }

        [Authorize(Roles = "Admin,User,HR")]
        [HttpPost("ask")]
        public async Task<IActionResult> Ask([FromBody] AskRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Question)) return BadRequest("question required");
            var answer = await _rag.AskAsync(req.Question, req.UserRole ?? "General");
            return Ok(new { answer });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] FileUploadDto dto)
        {
            if (dto.File == null)
                return BadRequest("File required");

            using var s = dto.File.OpenReadStream();
            var path = await _rag.UploadAndIndexAsync(s, dto.File.FileName);
            return Ok(new { path });
        }
    }


    public class FileUploadDto
    {
        [Required]
        public IFormFile File { get; set; }
    }
    public record AskRequest(string Question, string? UserRole);
}
