
using System.ComponentModel.DataAnnotations;

namespace LeonidaLife.Models
{
    public class Weapon
    {
        public int WeaponID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string WeaponType { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Range(1, 100)]
        public int DamageRating { get; set; }

        [Range(1, 100)]
        public int AccuracyRating { get; set; }

        [Range(1, 100)]
        public int FireRateRating { get; set; }
    }
}