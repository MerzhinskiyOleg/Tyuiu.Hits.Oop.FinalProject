using System.ComponentModel.DataAnnotations.Schema;

namespace Tyuiu.Hits.Oop.FinalProject.Data.Entities
{
    public class PlaylistComposition
    {
        public int PlaylistId { get; set; }

        [ForeignKey(nameof(PlaylistId))]
        public Playlist Playlist { get; set; } = null!;

        public int CompositionId { get; set; }

        [ForeignKey(nameof(CompositionId))]
        public Composition Composition { get; set; } = null!;

        public int Position { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.Now;
    }
}
