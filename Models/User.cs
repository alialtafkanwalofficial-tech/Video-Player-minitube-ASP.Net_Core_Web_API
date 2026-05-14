// ============================================================
// Models/User.cs  – EF Core entity for the Users table
// ============================================================
namespace MiniYouTube.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Video>   Videos   { get; set; } = new List<Video>();
    public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    public ICollection<Like>    Likes    { get; set; } = new List<Like>();
}
