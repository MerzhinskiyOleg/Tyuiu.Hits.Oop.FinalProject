using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tyuiu.Hits.Oop.FinalProject.Data.Entities
{
    public class Composition
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название композиции")]
        [StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Выберите исполнителя")]
        public int ArtistId { get; set; }

        [ForeignKey(nameof(ArtistId))]
        public Artist? Artist { get; set; }

        public int? AlbumId { get; set; }

        [ForeignKey(nameof(AlbumId))]
        public Album? Album { get; set; }

        [StringLength(80)]
        public string? Genre { get; set; }

        [Range(1, 7200, ErrorMessage = "Длительность должна быть больше нуля")]
        public int DurationSeconds { get; set; }

        [Range(1900, 2100, ErrorMessage = "Введите корректный год")]
        public int? ReleaseYear { get; set; }

        [StringLength(500)]
        public string? AudioUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<PlaylistComposition> PlaylistCompositions { get; set; } = new List<PlaylistComposition>();
    }
}
