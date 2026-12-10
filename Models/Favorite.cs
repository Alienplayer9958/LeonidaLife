
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace LeonidaLife.Models
{
    public class Favorite
    {
        public int FavoriteID { get; set; }

        [Required]
        public string UserID { get; set; } = string.Empty;

        public IdentityUser? User { get; set; }

        [Required]
        public int LocationID { get; set; }

        public Location? Location { get; set; }

        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
    }
}