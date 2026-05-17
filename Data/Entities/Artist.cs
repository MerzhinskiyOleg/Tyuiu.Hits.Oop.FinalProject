using System.ComponentModel.DataAnnotations;

namespace Tyuiu.Hits.Oop.FinalProject.Data.Entities
{
    public class Artist
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите имя исполнителя")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(80)]
        public string? Country { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<Album> Albums { get; set; } = new List<Album>();
        public List<Composition> Compositions { get; set; } = new List<Composition>();
    }
}
