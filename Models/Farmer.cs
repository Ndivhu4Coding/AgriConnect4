using System.ComponentModel.DataAnnotations;

namespace AgriConnect4.Models
{
    public class Farmer
    {
        [Key]
        public int Id { get; set; } 

        [Required]
        public string? FullName { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; } = string.Empty;

        // This links the farmer to an IdentityUser
        public string? UserId { get; set; } = string.Empty;

        // Navigation property (optional)
        public ICollection<Product> Product { get; set; } = new List<Product>();

    }
}
