using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect4.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string? Name { get; set; }  // ✅ Nullable

        public string? Category { get; set; }  // ✅ Nullable

        [StringLength(50, ErrorMessage = "Description cannot exceed 50 characters.")]
        public string? Description { get; set; }  // ✅ Nullable

        [Range(0.01, 100000, ErrorMessage = "Price must be greater than 0.")]
        public float Price { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1.")]
        public int Quantity { get; set; }

        // Foreign key to Farmer
        public int FarmerId { get; set; }

        [ForeignKey("FarmerId")]
        public Farmer? Farmer { get; set; }  // ✅ Nullable
    }
}