// ============================================================
// Controllers/CommentController.cs
// Add and list comments for a video
// ============================================================
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniYouTube.Data;
using MiniYouTube.DTOs;
using MiniYouTube.Models;
using System.Security.Claims;

namespace MiniYouTube.Controllers;

[ApiController]
[Route("api/[controller]")]   // → /api/comments
public class CommentController : ControllerBase
{
    private readonly AppDbContext _db;

    public CommentController(AppDbContext db) => _db = db;

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ── GET /api/comments/video/{videoId} ─── All comments for a video
    [HttpGet("video/{videoId}")]
    public async Task<IActionResult> GetByVideo(int videoId)
    {
        var comments = await _db.Comments
            .Include(c => c.User)
            .Where(c => c.VideoId == videoId)
            .OrderByDescending(c => c.CreatedAt)
            .Select(c => new CommentDto
            {
                Id        = c.Id,
                Text      = c.Text,
                CreatedAt = c.CreatedAt,
                UserId    = c.UserId,
                Username  = c.User.Username,
                VideoId   = c.VideoId
            })
            .ToListAsync();

        return Ok(comments);
    }

    // ── POST /api/comments ─── Add a comment (auth required)
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Add([FromBody] CommentCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Text))
            return BadRequest(new { message = "Comment text cannot be empty." });

        // Check video exists
        if (!await _db.Videos.AnyAsync(v => v.Id == dto.VideoId))
            return NotFound(new { message = "Video not found." });

        var comment = new Comment
        {
            Text    = dto.Text,
            VideoId = dto.VideoId,
            UserId  = CurrentUserId
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();

        // Load user for the response
        await _db.Entry(comment).Reference(c => c.User).LoadAsync();

        return Ok(new CommentDto
        {
            Id        = comment.Id,
            Text      = comment.Text,
            CreatedAt = comment.CreatedAt,
            UserId    = comment.UserId,
            Username  = comment.User.Username,
            VideoId   = comment.VideoId
        });
    }
}
