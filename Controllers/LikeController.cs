// ============================================================
// Controllers/LikeController.cs
// Like / Dislike a video – one reaction per user per video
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
[Route("api/[controller]")]   // → /api/likes
public class LikeController : ControllerBase
{
    private readonly AppDbContext _db;

    public LikeController(AppDbContext db) => _db = db;

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ── GET /api/likes/video/{videoId} ─── Like summary for a video
    [HttpGet("video/{videoId}")]
    public async Task<IActionResult> GetSummary(int videoId)
    {
        var likes = await _db.Likes
            .Where(l => l.VideoId == videoId)
            .ToListAsync();

        // Check if the current user (if logged in) has reacted
        bool? userReaction = null;
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId    = CurrentUserId;
            var userLike  = likes.FirstOrDefault(l => l.UserId == userId);
            if (userLike != null) userReaction = userLike.IsLike;
        }

        return Ok(new LikeSummaryDto
        {
            LikeCount    = likes.Count(l => l.IsLike),
            DislikeCount = likes.Count(l => !l.IsLike),
            UserReaction = userReaction
        });
    }

    // ── POST /api/likes ─── Like or dislike a video
    // If the user reacts the same way again → remove the reaction (toggle off)
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> React([FromBody] LikeDto dto)
    {
        if (!await _db.Videos.AnyAsync(v => v.Id == dto.VideoId))
            return NotFound(new { message = "Video not found." });

        var userId   = CurrentUserId;
        var existing = await _db.Likes
            .FirstOrDefaultAsync(l => l.VideoId == dto.VideoId && l.UserId == userId);

        if (existing != null)
        {
            if (existing.IsLike == dto.IsLike)
            {
                // Same reaction again → remove it (toggle off)
                _db.Likes.Remove(existing);
            }
            else
            {
                // Switch reaction (like → dislike or vice versa)
                existing.IsLike = dto.IsLike;
            }
        }
        else
        {
            // First reaction from this user on this video
            _db.Likes.Add(new Like
            {
                VideoId = dto.VideoId,
                UserId  = userId,
                IsLike  = dto.IsLike
            });
        }

        await _db.SaveChangesAsync();

        // Return updated summary
        var allLikes = await _db.Likes.Where(l => l.VideoId == dto.VideoId).ToListAsync();
        var me       = allLikes.FirstOrDefault(l => l.UserId == userId);

        return Ok(new LikeSummaryDto
        {
            LikeCount    = allLikes.Count(l => l.IsLike),
            DislikeCount = allLikes.Count(l => !l.IsLike),
            UserReaction = me?.IsLike
        });
    }
}
