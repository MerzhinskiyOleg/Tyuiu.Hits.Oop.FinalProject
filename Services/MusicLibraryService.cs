using Microsoft.EntityFrameworkCore;
using Tyuiu.Hits.Oop.FinalProject.Data;
using Tyuiu.Hits.Oop.FinalProject.Data.Entities;

namespace Tyuiu.Hits.Oop.FinalProject.Services
{
    public class MusicLibraryService : IMusicLibraryService
    {
        private readonly ApplicationDbContext _context;

        public MusicLibraryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Artist>> GetArtistsAsync()
        {
            return await _context.Artists
                .Include(a => a.Albums)
                .Include(a => a.Compositions)
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        public async Task<Artist?> GetArtistAsync(int id)
        {
            return await _context.Artists
                .Include(a => a.Albums)
                .Include(a => a.Compositions)
                .ThenInclude(c => c.Album)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task SaveArtistAsync(Artist artist)
        {
            if (artist.Id == 0)
            {
                artist.CreatedAt = DateTime.Now;
                _context.Artists.Add(artist);
            }
            else
            {
                var existing = await _context.Artists.FindAsync(artist.Id);
                if (existing == null)
                {
                    return;
                }

                existing.Name = artist.Name;
                existing.Country = artist.Country;
                existing.Description = artist.Description;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteArtistAsync(int id)
        {
            var artist = await _context.Artists
                .Include(a => a.Albums)
                .Include(a => a.Compositions)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (artist == null)
            {
                return true;
            }

            if (artist.Albums.Any() || artist.Compositions.Any())
            {
                return false;
            }

            _context.Artists.Remove(artist);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Album>> GetAlbumsAsync()
        {
            return await _context.Albums
                .Include(a => a.Artist)
                .Include(a => a.Compositions)
                .OrderBy(a => a.Title)
                .ToListAsync();
        }

        public async Task<Album?> GetAlbumAsync(int id)
        {
            return await _context.Albums
                .Include(a => a.Artist)
                .Include(a => a.Compositions)
                .ThenInclude(c => c.Artist)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task SaveAlbumAsync(Album album)
        {
            if (album.Id == 0)
            {
                album.CreatedAt = DateTime.Now;
                _context.Albums.Add(album);
            }
            else
            {
                var existing = await _context.Albums.FindAsync(album.Id);
                if (existing == null)
                {
                    return;
                }

                existing.Title = album.Title;
                existing.ArtistId = album.ArtistId;
                existing.ReleaseYear = album.ReleaseYear;
                existing.Genre = album.Genre;
                existing.CoverUrl = album.CoverUrl;
                existing.Description = album.Description;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAlbumAsync(int id)
        {
            var album = await _context.Albums
                .Include(a => a.Compositions)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (album == null)
            {
                return;
            }

            foreach (var composition in album.Compositions)
            {
                composition.AlbumId = null;
            }

            _context.Albums.Remove(album);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Composition>> GetCompositionsAsync()
        {
            return await _context.Compositions
                .Include(c => c.Artist)
                .Include(c => c.Album)
                .OrderBy(c => c.Title)
                .ToListAsync();
        }

        public async Task<List<Composition>> GetLatestCompositionsAsync(int count)
        {
            return await _context.Compositions
                .Include(c => c.Artist)
                .Include(c => c.Album)
                .OrderByDescending(c => c.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Composition?> GetCompositionAsync(int id)
        {
            return await _context.Compositions
                .Include(c => c.Artist)
                .Include(c => c.Album)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task SaveCompositionAsync(Composition composition)
        {
            if (composition.AlbumId == 0)
            {
                composition.AlbumId = null;
            }

            if (composition.Id == 0)
            {
                composition.CreatedAt = DateTime.Now;
                _context.Compositions.Add(composition);
            }
            else
            {
                var existing = await _context.Compositions.FindAsync(composition.Id);
                if (existing == null)
                {
                    return;
                }

                existing.Title = composition.Title;
                existing.ArtistId = composition.ArtistId;
                existing.AlbumId = composition.AlbumId;
                existing.Genre = composition.Genre;
                existing.DurationSeconds = composition.DurationSeconds;
                existing.ReleaseYear = composition.ReleaseYear;
                existing.AudioUrl = composition.AudioUrl;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteCompositionAsync(int id)
        {
            var composition = await _context.Compositions.FindAsync(id);
            if (composition == null)
            {
                return;
            }

            var links = _context.PlaylistCompositions.Where(x => x.CompositionId == id);
            _context.PlaylistCompositions.RemoveRange(links);
            _context.Compositions.Remove(composition);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Playlist>> GetPlaylistsAsync(string userId)
        {
            return await _context.Playlists
                .Include(p => p.PlaylistCompositions)
                .ThenInclude(x => x.Composition)
                .Where(p => p.OwnerUserId == userId)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Playlist?> GetPlaylistAsync(int id, string userId)
        {
            return await _context.Playlists
                .Include(p => p.PlaylistCompositions)
                .ThenInclude(x => x.Composition)
                .ThenInclude(c => c.Artist)
                .Include(p => p.PlaylistCompositions)
                .ThenInclude(x => x.Composition)
                .ThenInclude(c => c.Album)
                .FirstOrDefaultAsync(p => p.Id == id && p.OwnerUserId == userId);
        }

        public async Task SavePlaylistAsync(Playlist playlist)
        {
            if (playlist.Id == 0)
            {
                playlist.CreatedAt = DateTime.Now;
                _context.Playlists.Add(playlist);
            }
            else
            {
                var existing = await _context.Playlists
                    .FirstOrDefaultAsync(p => p.Id == playlist.Id && p.OwnerUserId == playlist.OwnerUserId);

                if (existing == null)
                {
                    return;
                }

                existing.Name = playlist.Name;
                existing.Description = playlist.Description;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeletePlaylistAsync(int id, string userId)
        {
            var playlist = await _context.Playlists
                .FirstOrDefaultAsync(p => p.Id == id && p.OwnerUserId == userId);

            if (playlist == null)
            {
                return;
            }

            _context.Playlists.Remove(playlist);
            await _context.SaveChangesAsync();
        }

        public async Task AddCompositionToPlaylistAsync(int playlistId, int compositionId, string userId)
        {
            var playlist = await _context.Playlists
                .Include(p => p.PlaylistCompositions)
                .FirstOrDefaultAsync(p => p.Id == playlistId && p.OwnerUserId == userId);

            if (playlist == null || playlist.PlaylistCompositions.Any(x => x.CompositionId == compositionId))
            {
                return;
            }

            var position = playlist.PlaylistCompositions.Any()
                ? playlist.PlaylistCompositions.Max(x => x.Position) + 1
                : 1;

            playlist.PlaylistCompositions.Add(new PlaylistComposition
            {
                PlaylistId = playlistId,
                CompositionId = compositionId,
                Position = position,
                AddedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();
        }

        public async Task RemoveCompositionFromPlaylistAsync(int playlistId, int compositionId, string userId)
        {
            var playlist = await _context.Playlists
                .FirstOrDefaultAsync(p => p.Id == playlistId && p.OwnerUserId == userId);

            if (playlist == null)
            {
                return;
            }

            var link = await _context.PlaylistCompositions
                .FirstOrDefaultAsync(x => x.PlaylistId == playlistId && x.CompositionId == compositionId);

            if (link == null)
            {
                return;
            }

            _context.PlaylistCompositions.Remove(link);
            await _context.SaveChangesAsync();
        }

        public async Task MoveCompositionAsync(int playlistId, int compositionId, string userId, int direction)
        {
            var playlist = await _context.Playlists
                .Include(p => p.PlaylistCompositions)
                .FirstOrDefaultAsync(p => p.Id == playlistId && p.OwnerUserId == userId);

            if (playlist == null)
            {
                return;
            }

            var ordered = playlist.PlaylistCompositions
                .OrderBy(x => x.Position)
                .ToList();

            var index = ordered.FindIndex(x => x.CompositionId == compositionId);
            var newIndex = index + direction;

            if (index < 0 || newIndex < 0 || newIndex >= ordered.Count)
            {
                return;
            }

            var current = ordered[index];
            var other = ordered[newIndex];
            var oldPosition = current.Position;
            current.Position = other.Position;
            other.Position = oldPosition;

            await _context.SaveChangesAsync();
        }

        public async Task<ProfileStats> GetProfileStatsAsync(string userId)
        {
            return new ProfileStats
            {
                PlaylistCount = await _context.Playlists.CountAsync(p => p.OwnerUserId == userId),
                CompositionCount = await _context.Compositions.CountAsync(),
                AlbumCount = await _context.Albums.CountAsync()
            };
        }
    }
}
