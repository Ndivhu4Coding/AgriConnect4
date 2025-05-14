using AgriConnect4.Models;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect4.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) 
           
        {
        }
        public DbSet<Farmer> Farmer { get; set; }  // ✅ Matches migrated table  
        public DbSet<Product> Product { get; set; } // ✅ This should exist in DB  
        public DbSet<Employee> Employee { get; set; } // ✅ This should exist in DB  

    }
}
