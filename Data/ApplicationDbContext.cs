using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tyuiu.Hits.Oop.FinalProject.Data.Entities;

namespace Tyuiu.Hits.Oop.FinalProject.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Artist> Artists { get; set; } = null!;
    public DbSet<Album> Albums { get; set; } = null!;
    public DbSet<Composition> Compositions { get; set; } = null!;
    public DbSet<Playlist> Playlists { get; set; } = null!;
    public DbSet<PlaylistComposition> PlaylistCompositions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<PlaylistComposition>()
            .HasKey(x => new { x.PlaylistId, x.CompositionId });

        builder.Entity<PlaylistComposition>()
            .HasOne(x => x.Playlist)
            .WithMany(x => x.PlaylistCompositions)
            .HasForeignKey(x => x.PlaylistId);

        builder.Entity<PlaylistComposition>()
            .HasOne(x => x.Composition)
            .WithMany(x => x.PlaylistCompositions)
            .HasForeignKey(x => x.CompositionId);

        builder.Entity<Composition>()
            .HasOne(x => x.Album)
            .WithMany(x => x.Compositions)
            .HasForeignKey(x => x.AlbumId)
            .IsRequired(false);
    }
}
