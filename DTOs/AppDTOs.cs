// ============================================================
// DTOs/AuthDTOs.cs  – Data Transfer Objects for Auth endpoints
// DTOs prevent exposing internal model details to the client
// ============================================================
namespace MiniYouTube.DTOs;

// ── Registration ─────────────────────────────────────────────
public class RegisterDto
{
    public string Username { get; set; } = string.Empty;
    public string Email    { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

// ── Login ────────────────────────────────────────────────────
public class LoginDto
{
    public string Email    { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

// ── Login response – sends back JWT + basic user info ────────
public class AuthResponseDto
{
    public string Token    { get; set; } = string.Empty;
    public int    UserId   { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email    { get; set; } = string.Empty;
}

// ── Video upload/create ───────────────────────────────────────
public class VideoCreateDto
{
    public string  Title       { get; set; } = string.Empty;
    public string? Description { get; set; }
    // Files come in via IFormFile, not this DTO
}

// ── Video response sent to client ────────────────────────────
public class VideoDto
{
    public int     Id            { get; set; }
    public string  Title         { get; set; } = string.Empty;
    public string? Description   { get; set; }
    public string  FilePath      { get; set; } = string.Empty;
    public string? ThumbnailPath { get; set; }
    public int     Views         { get; set; }
    public DateTime CreatedAt    { get; set; }
    public int     UserId        { get; set; }
    public string  Username      { get; set; } = string.Empty;
    public int     LikeCount     { get; set; }
    public int     DislikeCount  { get; set; }
    public int     CommentCount  { get; set; }
}

// ── Comment create ────────────────────────────────────────────
public class CommentCreateDto
{
    public string Text    { get; set; } = string.Empty;
    public int    VideoId { get; set; }
}

// ── Comment response ──────────────────────────────────────────
public class CommentDto
{
    public int      Id        { get; set; }
    public string   Text      { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int      UserId    { get; set; }
    public string   Username  { get; set; } = string.Empty;
    public int      VideoId   { get; set; }
}

// ── Like / Dislike request ────────────────────────────────────
public class LikeDto
{
    public int  VideoId { get; set; }
    public bool IsLike  { get; set; }   // true = like, false = dislike
}

// ── Like summary returned to client ──────────────────────────
public class LikeSummaryDto
{
    public int  LikeCount    { get; set; }
    public int  DislikeCount { get; set; }
    public bool? UserReaction { get; set; }  // null = no reaction, true = liked, false = disliked
}
