using AgriConnect4.Data;
using AgriConnect4.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect4
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure EF Core and Identity
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            // Add Identity with roles, disabling email confirmation for login testing
            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false; // 🚀 Allows login without email confirmation
            })
            .AddRoles<IdentityRole>() // Ensure roles are added to the DI container
            .AddEntityFrameworkStores<ApplicationDbContext>();

            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();

            // ✅ Assign Employee & Farmer roles based on email
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Events.OnSignedIn = async context =>
                {
                    using var scope = context.HttpContext.RequestServices.CreateScope();
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    var user = context.Principal != null ? await userManager.GetUserAsync(context.Principal) : null;

                    if (user != null)
                    {
                        // ✅ Assign "employee" role based on email
                        if (!await userManager.IsInRoleAsync(user, "employee") && user.Email.Contains("employee"))
                        {
                            await userManager.AddToRoleAsync(user, "employee");
                        }

                        // ✅ Assign "farmer" role based on email
                        if (!await userManager.IsInRoleAsync(user, "farmer") && user.Email.Contains("farmer"))
                        {
                            await userManager.AddToRoleAsync(user, "farmer");

                            var exists = await dbContext.Farmer.AnyAsync(f => f.UserId == user.Id);
                            if (!exists)
                            {
                                var farmer = new Farmer
                                {
                                    FullName = user.UserName ?? "Default Name",
                                    Email = user.Email ?? "NoEmail@domain.com",
                                    UserId = user.Id
                                };

                                dbContext.Farmer.Add(farmer);
                                await dbContext.SaveChangesAsync();
                            }
                        }
                    }
                };

            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.MapRazorPages();

            // ✅ Ensure roles are created on startup
            using (var scope = app.Services.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                var roleNames = new[] { "admin", "farmer", "employee", "user" };
                foreach (var roleName in roleNames)
                {
                    if (!await roleManager.RoleExistsAsync(roleName))
                    {
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                    }
                }
            }

            builder.Logging.AddConsole();
            await app.RunAsync();
        }
    }
}
