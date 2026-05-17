using System.ComponentModel.DataAnnotations;

namespace Tyuiu.Hits.Oop.FinalProject.Data.Entities
{
    public class Playlist
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название плейлиста")]
        [StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public string OwnerUserId { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<PlaylistComposition> PlaylistCompositions { get; set; } = new List<PlaylistComposition>();
    }
}
