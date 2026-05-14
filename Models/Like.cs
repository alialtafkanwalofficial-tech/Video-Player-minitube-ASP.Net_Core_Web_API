// ============================================================
// Models/Like.cs  – EF Core entity for the Likes table
// ============================================================
namespace MiniYouTube.Models;

public class Like
{
    public int Id { get; set; }
    public bool IsLike { get; set; }      // true = Like, false = Dislike
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign keys
    public int VideoId { get; set; }
    public Video Video { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
