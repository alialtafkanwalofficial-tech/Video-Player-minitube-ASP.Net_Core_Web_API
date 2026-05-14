// ============================================================
// Models/Video.cs  – EF Core entity for the Videos table
// ============================================================
namespace MiniYouTube.Models;

public class Video
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string FilePath { get; set; } = string.Empty;          // Disk path to video file
    public string? ThumbnailPath { get; set; }                    // Disk path to thumbnail
    public int Views { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign key – the uploader
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Navigation properties
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like>    Likes    { get; set; } = new List<Like>();
}
