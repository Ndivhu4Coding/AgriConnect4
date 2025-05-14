using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect4.Data;
using AgriConnect4.Models;
using Microsoft.AspNetCore.Identity;

namespace AgriConnect4.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ProductsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _userManager = userManager;
        }

        // ✅ Farmers can add products
        public IActionResult Create()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return View("AccessDenied");
            }

            var userId = _userManager.GetUserId(User);
            var farmer = _context.Farmer.FirstOrDefault(f => f.UserId == userId);

            if (farmer == null)
            {
                return View("AccessDenied");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Category,Description,Price,Quantity")] Product product)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return View("AccessDenied");
            }

            var userId = _userManager.GetUserId(User);
            var farmer = await _context.Farmer.FirstOrDefaultAsync(f => f.UserId == userId);

            if (farmer == null)
            {
                return View("AccessDenied");
            }

            // ✅ Assign Farmer ID before saving
            product.FarmerId = farmer.Id;

            if (ModelState.IsValid)
            {
                _context.Product.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(product);
        }

        // ✅ Farmers see only their own products, employees can filter
        public async Task<IActionResult> Index(string category, int? farmerId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return View("AccessDenied");
            }

            var userId = _userManager.GetUserId(User);
            var farmer = await _context.Farmer.FirstOrDefaultAsync(f => f.UserId == userId);
            var products = _context.Product.AsQueryable();

            if (User.IsInRole("employee"))
            {
                // ✅ Employees filter by category or farmer ID
                if (!string.IsNullOrEmpty(category))
                {
                    products = products.Where(p => p.Category.Contains(category));
                }

                if (farmerId.HasValue)
                {
                    products = products.Where(p => p.FarmerId == farmerId);
                }
            }
            else if (farmer != null)
            {
                // ✅ Farmers see only their own products
                products = products.Where(p => p.FarmerId == farmer.Id);
            }
            else
            {
                return View("AccessDenied");
            }

            return View(await products.ToListAsync());
        }

        // ✅ Farmers can delete only their own products
        public async Task<IActionResult> Delete(int? id)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return View("AccessDenied");
            }

            var userId = _userManager.GetUserId(User);
            var farmer = await _context.Farmer.FirstOrDefaultAsync(f => f.UserId == userId);
            var product = await _context.Product.FirstOrDefaultAsync(m => m.Id == id);

            if (farmer == null || product == null || product.FarmerId != farmer.Id)
            {
                return View("AccessDenied"); // ✅ Ensure only the owner can delete their products
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return View("AccessDenied");
            }

            var userId = _userManager.GetUserId(User);
            var farmer = await _context.Farmer.FirstOrDefaultAsync(f => f.UserId == userId);
            var product = await _context.Product.FindAsync(id);

            if (farmer == null || product == null || product.FarmerId != farmer.Id)
            {
                return View("AccessDenied"); // ✅ Prevent farmers from deleting products they don’t own
            }

            _context.Product.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
