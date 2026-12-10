
using LeonidaLife.Data;
using LeonidaLife.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LeonidaLife.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public FavoritesController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Favorites
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var favorites = await _context.Favorites
                .Include(f => f.Location)
                .ThenInclude(l => l!.Category)
                .Where(f => f.UserID == userId)
                .ToListAsync();

            return View(favorites);
        }

        // GET: Favorites/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Locations = await _context.Locations
                .OrderBy(l => l.Name)
                .ToListAsync();

            return View();
        }

        // POST: Favorites/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int locationID)
        {
            var userId = _userManager.GetUserId(User);

            var locationExists = await _context.Locations
                .AnyAsync(l => l.LocationID == locationID);

            if (!locationExists)
            {
                return NotFound();
            }

            var alreadyFavorited = await _context.Favorites
                .AnyAsync(f =>
                    f.UserID == userId &&
                    f.LocationID == locationID);

            if (alreadyFavorited)
            {
                ModelState.AddModelError(
                    "",
                    "This location is already in your favorites.");

                ViewBag.Locations = await _context.Locations
                    .OrderBy(l => l.Name)
                    .ToListAsync();

                return View();
            }

            var favorite = new Favorite
            {
                UserID = userId!,
                LocationID = locationID
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: Favorites/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f =>
                    f.FavoriteID == id &&
                    f.UserID == userId);

            if (favorite == null)
            {
                return NotFound();
            }

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}