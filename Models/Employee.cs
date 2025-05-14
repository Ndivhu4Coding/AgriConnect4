using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgriConnect4.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string JobTitle { get; set; } = string.Empty;  // e.g. Admin, Field Agent

        public required string Department { get; set; } = string.Empty;

        [ForeignKey("User")]
        public string UserId { get; set; }


        public IdentityUser User { get; set; } 
    }
}
