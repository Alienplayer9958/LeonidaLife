
using System.ComponentModel.DataAnnotations;

namespace LeonidaLife.Models
{
    public class LeonidaActivity
    {
        [Key]
        public int ActivityID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Difficulty { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Required]
        public int LocationID { get; set; }

        public Location? Location { get; set; }
    }
}