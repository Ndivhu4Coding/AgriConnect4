using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect4.Data;
using AgriConnect4.Models;

namespace AgriConnect4.Controllers
{
    public class FarmersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public FarmersController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ✅ Employees can view all farmers (Based on email check)
        public async Task<IActionResult> Index()
        {
            if (!User.Identity.IsAuthenticated || !User.Identity.Name.Contains("employee"))
            {
                return View("AccessDenied");
            }

            var farmers = await _context.Farmer.ToListAsync();
            return View(farmers);
        }

        // ✅ Employees can add new farmers
        public IActionResult Create()
        {
            if (!User.Identity.IsAuthenticated || !User.Identity.Name.Contains("employee"))
            {
                return View("AccessDenied");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FullName,Email,UserId")] Farmer farmer)
        {
            if (!User.Identity.IsAuthenticated || !User.Identity.Name.Contains("employee"))
            {
                return View("AccessDenied");
            }

            if (ModelState.IsValid)
            {
                _context.Farmer.Add(farmer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(farmer);
        }

        // ✅ Employees can view farmer details
        public async Task<IActionResult> Details(int? id)
        {
            if (!User.Identity.IsAuthenticated || !User.Identity.Name.Contains("employee"))
            {
                return View("AccessDenied");
            }

            if (id == null)
            {
                return NotFound();
            }

            var farmer = await _context.Farmer.FirstOrDefaultAsync(m => m.Id == id);
            if (farmer == null)
            {
                return NotFound();
            }

            return View(farmer);
        }

        // ✅ Check if a farmer exists
        private bool FarmerExists(int id)
        {
            return _context.Farmer.Any(e => e.Id == id);
        }
    }
}
