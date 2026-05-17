using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tyuiu.Hits.Oop.FinalProject.Data.Entities
{
    public class Album
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название альбома")]
        [StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Выберите исполнителя")]
        public int ArtistId { get; set; }

        [ForeignKey(nameof(ArtistId))]
        public Artist? Artist { get; set; }

        [Range(1900, 2100, ErrorMessage = "Введите корректный год")]
        public int? ReleaseYear { get; set; }

        [StringLength(80)]
        public string? Genre { get; set; }

        [StringLength(500)]
        public string? CoverUrl { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<Composition> Compositions { get; set; } = new List<Composition>();
    }
}
