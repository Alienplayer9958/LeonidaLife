
using System.ComponentModel.DataAnnotations;

namespace LeonidaLife.Models
{
    public class Category
    {
        public int CategoryID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public ICollection<Location> Locations { get; set; }
            = new List<Location>();
    }
}