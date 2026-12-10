
using System.ComponentModel.DataAnnotations;

namespace LeonidaLife.Models
{
    public class Location
    {
        public int LocationID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Region { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Required]
        public int CategoryID { get; set; }

        public Category? Category { get; set; }

        public ICollection<LeonidaActivity> Activities { get; set; }
            = new List<LeonidaActivity>();

        public ICollection<Favorite> Favorites { get; set; }
            = new List<Favorite>();
    }
}