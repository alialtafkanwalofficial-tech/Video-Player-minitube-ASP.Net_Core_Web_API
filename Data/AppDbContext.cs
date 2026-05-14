// ============================================================
// Data/AppDbContext.cs  – EF Core database context
// Registers all entities and configures relationships
// ============================================================
using Microsoft.EntityFrameworkCore;
using MiniYouTube.Models;

namespace MiniYouTube.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // DbSet = one property per table
    public DbSet<User>    Users    => Set<User>();
    public DbSet<Video>   Videos   => Set<Video>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Like>    Likes    => Set<Like>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Users ────────────────────────────────────────────
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50);
            e.Property(u => u.Email).HasMaxLength(100);
            e.Property(u => u.PasswordHash).HasMaxLength(255);
        });

        // ── Videos ───────────────────────────────────────────
        modelBuilder.Entity<Video>(e =>
        {
            e.Property(v => v.Title).HasMaxLength(200);
            e.Property(v => v.Description).HasMaxLength(2000);
            e.Property(v => v.FilePath).HasMaxLength(500);
            e.Property(v => v.ThumbnailPath).HasMaxLength(500);

            // When a user is deleted, their videos are deleted too
            e.HasOne(v => v.User)
             .WithMany(u => u.Videos)
             .HasForeignKey(v => v.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Comments ─────────────────────────────────────────
        modelBuilder.Entity<Comment>(e =>
        {
            e.Property(c => c.Text).HasMaxLength(1000);

            e.HasOne(c => c.Video)
             .WithMany(v => v.Comments)
             .HasForeignKey(c => c.VideoId)
             .OnDelete(DeleteBehavior.Cascade);

            // Restrict so deleting a user doesn't cascade-delete comments
            // (keeps referential integrity simple)
            e.HasOne(c => c.User)
             .WithMany(u => u.Comments)
             .HasForeignKey(c => c.UserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Likes ─────────────────────────────────────────────
        modelBuilder.Entity<Like>(e =>
        {
            // One like/dislike per user per video
            e.HasIndex(l => new { l.VideoId, l.UserId }).IsUnique();

            e.HasOne(l => l.Video)
             .WithMany(v => v.Likes)
             .HasForeignKey(l => l.VideoId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(l => l.User)
             .WithMany(u => u.Likes)
             .HasForeignKey(l => l.UserId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
