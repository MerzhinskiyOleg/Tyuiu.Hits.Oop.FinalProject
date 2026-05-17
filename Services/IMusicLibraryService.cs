using Tyuiu.Hits.Oop.FinalProject.Data;
using Tyuiu.Hits.Oop.FinalProject.Data.Entities;

namespace Tyuiu.Hits.Oop.FinalProject.Services
{
    public interface IMusicLibraryService
    {
        Task<List<Artist>> GetArtistsAsync();
        Task<Artist?> GetArtistAsync(int id);
        Task SaveArtistAsync(Artist artist);
        Task<bool> DeleteArtistAsync(int id);

        Task<List<Album>> GetAlbumsAsync();
        Task<Album?> GetAlbumAsync(int id);
        Task SaveAlbumAsync(Album album);
        Task DeleteAlbumAsync(int id);

        Task<List<Composition>> GetCompositionsAsync();
        Task<List<Composition>> GetLatestCompositionsAsync(int count);
        Task<Composition?> GetCompositionAsync(int id);
        Task SaveCompositionAsync(Composition composition);
        Task DeleteCompositionAsync(int id);

        Task<List<Playlist>> GetPlaylistsAsync(string userId);
        Task<Playlist?> GetPlaylistAsync(int id, string userId);
        Task SavePlaylistAsync(Playlist playlist);
        Task DeletePlaylistAsync(int id, string userId);
        Task AddCompositionToPlaylistAsync(int playlistId, int compositionId, string userId);
        Task RemoveCompositionFromPlaylistAsync(int playlistId, int compositionId, string userId);
        Task MoveCompositionAsync(int playlistId, int compositionId, string userId, int direction);

        Task<ProfileStats> GetProfileStatsAsync(string userId);
    }
}
