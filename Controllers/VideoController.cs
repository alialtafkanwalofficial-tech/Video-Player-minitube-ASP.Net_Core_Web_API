// ============================================================
// Controllers/VideoController.cs
// CRUD for videos + file upload + search + view count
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
[Route("api/[controller]")]   // → /api/videos
public class VideoController : ControllerBase
{
    private readonly AppDbContext  _db;
    private readonly IWebHostEnvironment _env;

    public VideoController(AppDbContext db, IWebHostEnvironment env)
    {
        _db  = db;
        _env = env;
    }

    // Helper: get the logged-in user's Id from the JWT claims
    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ── GET /api/videos ─── List all videos (newest first) ───
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search)
    {
        var query = _db.Videos
            .Include(v => v.User)
            .Include(v => v.Likes)
            .Include(v => v.Comments)
            .AsQueryable();

        // If a search term is provided, filter by title (case-insensitive)
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(v => v.Title.Contains(search));

        var videos = await query
            .OrderByDescending(v => v.CreatedAt)
            .Select(v => MapToDto(v))
            .ToListAsync();

        return Ok(videos);
    }

    // ── GET /api/videos/{id} ─── Single video detail ─────────
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var video = await _db.Videos
            .Include(v => v.User)
            .Include(v => v.Likes)
            .Include(v => v.Comments)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (video == null) return NotFound(new { message = "Video not found." });

        return Ok(MapToDto(video));
    }

    // ── POST /api/videos/{id}/view ─── Increment view count ──
    [HttpPost("{id}/view")]
    public async Task<IActionResult> IncrementView(int id)
    {
        var video = await _db.Videos.FindAsync(id);
        if (video == null) return NotFound();

        video.Views++;
        await _db.SaveChangesAsync();
        return Ok(new { views = video.Views });
    }

    // ── POST /api/videos/upload ─── Upload a new video ───────
    [HttpPost("upload")]
    [Authorize]   // Must be logged in
    public async Task<IActionResult> Upload(
        [FromForm] VideoCreateDto dto,
        IFormFile videoFile,
        IFormFile? thumbnailFile)
    {
        if (videoFile == null || videoFile.Length == 0)
            return BadRequest(new { message = "Video file is required." });

        // Ensure upload directories exist
        var videosDir     = Path.Combine(_env.WebRootPath, "uploads", "videos");
        var thumbnailsDir = Path.Combine(_env.WebRootPath, "uploads", "thumbnails");
        Directory.CreateDirectory(videosDir);
        Directory.CreateDirectory(thumbnailsDir);

        // Save video file with a unique name to avoid collisions
        var videoExt      = Path.GetExtension(videoFile.FileName);
        var videoFileName = $"{Guid.NewGuid()}{videoExt}";
        var videoPath     = Path.Combine(videosDir, videoFileName);

        using (var stream = new FileStream(videoPath, FileMode.Create))
            await videoFile.CopyToAsync(stream);

        // Save thumbnail if provided
        string? thumbRelative = null;
        if (thumbnailFile != null && thumbnailFile.Length > 0)
        {
            var thumbExt      = Path.GetExtension(thumbnailFile.FileName);
            var thumbFileName = $"{Guid.NewGuid()}{thumbExt}";
            var thumbPath     = Path.Combine(thumbnailsDir, thumbFileName);

            using (var stream = new FileStream(thumbPath, FileMode.Create))
                await thumbnailFile.CopyToAsync(stream);

            thumbRelative = $"uploads/thumbnails/{thumbFileName}";
        }

        // Store relative paths in DB (served as static files)
        var video = new Video
        {
            Title         = dto.Title,
            Description   = dto.Description,
            FilePath      = $"uploads/videos/{videoFileName}",
            ThumbnailPath = thumbRelative,
            UserId        = CurrentUserId
        };

        _db.Videos.Add(video);
        await _db.SaveChangesAsync();

        // Re-fetch with user data to return full DTO
        await _db.Entry(video).Reference(v => v.User).LoadAsync();
        return Ok(MapToDto(video));
    }

    // ── DELETE /api/videos/{id} ─── Delete own video ─────────
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var video = await _db.Videos.FindAsync(id);
        if (video == null) return NotFound();

        // Only the owner can delete
        if (video.UserId != CurrentUserId)
            return Forbid();

        // Optionally delete physical files (best effort)
        TryDeleteFile(Path.Combine(_env.WebRootPath, video.FilePath));
        if (video.ThumbnailPath != null)
            TryDeleteFile(Path.Combine(_env.WebRootPath, video.ThumbnailPath));

        _db.Videos.Remove(video);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Video deleted." });
    }

    // ── Helper: map Video entity → VideoDto ───────────────────
    private static VideoDto MapToDto(Video v) => new()
    {
        Id            = v.Id,
        Title         = v.Title,
        Description   = v.Description,
        FilePath      = v.FilePath,
        ThumbnailPath = v.ThumbnailPath,
        Views         = v.Views,
        CreatedAt     = v.CreatedAt,
        UserId        = v.UserId,
        Username      = v.User?.Username ?? "",
        LikeCount     = v.Likes?.Count(l => l.IsLike)  ?? 0,
        DislikeCount  = v.Likes?.Count(l => !l.IsLike) ?? 0,
        CommentCount  = v.Comments?.Count ?? 0
    };

    private static void TryDeleteFile(string path)
    {
        try { if (System.IO.File.Exists(path)) System.IO.File.Delete(path); }
        catch { /* ignore errors when deleting files */ }
    }
}
