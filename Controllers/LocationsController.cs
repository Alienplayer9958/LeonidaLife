
using LeonidaLife.Data;
using LeonidaLife.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LeonidaLife.Controllers
{
    [Authorize]
    public class LocationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LocationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Locations
        [AllowAnonymous]
        public async Task<IActionResult> Index(
            string searchString,
            string sortOrder,
            int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CurrentSort"] = sortOrder;

            ViewData["NameSortParm"] =
                String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";

            ViewData["RegionSortParm"] =
                sortOrder == "region" ? "region_desc" : "region";

            ViewData["CategorySortParm"] =
                sortOrder == "category" ? "category_desc" : "category";

            var locations = _context.Locations
                .Include(l => l.Category)
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                locations = locations.Where(l =>
                    l.Name.Contains(searchString) ||
                    l.Region.Contains(searchString) ||
                    l.Description.Contains(searchString));
            }

            locations = sortOrder switch
            {
                "name_desc" => locations.OrderByDescending(l => l.Name),
                "region" => locations.OrderBy(l => l.Region),
                "region_desc" => locations.OrderByDescending(l => l.Region),
                "category" => locations.OrderBy(l => l.Category!.Name),
                "category_desc" => locations.OrderByDescending(l => l.Category!.Name),
                _ => locations.OrderBy(l => l.Name)
            };

            int pageSize = 6;

            return View(await PaginatedList<Location>.CreateAsync(
                locations.AsNoTracking(),
                pageNumber ?? 1,
                pageSize));
        }

        // GET: Locations/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var location = await _context.Locations
                .Include(l => l.Category)
                .Include(l => l.Activities)
                .FirstOrDefaultAsync(m => m.LocationID == id);

            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        // GET: Locations/Create
        public IActionResult Create()
        {
            ViewData["CategoryID"] = new SelectList(
                _context.Categories, "CategoryID", "Name");

            return View();
        }

        // POST: Locations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("LocationID,Name,Description,Region,ImageUrl,CategoryID")]
            Location location)
        {
            if (ModelState.IsValid)
            {
                _context.Add(location);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryID"] = new SelectList(
                _context.Categories,
                "CategoryID",
                "Name",
                location.CategoryID);

            return View(location);
        }

        // GET: Locations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var location = await _context.Locations.FindAsync(id);

            if (location == null)
            {
                return NotFound();
            }

            ViewData["CategoryID"] = new SelectList(
                _context.Categories,
                "CategoryID",
                "Name",
                location.CategoryID);

            return View(location);
        }

        // POST: Locations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("LocationID,Name,Description,Region,ImageUrl,CategoryID")]
            Location location)
        {
            if (id != location.LocationID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingLocation = await _context.Locations.FindAsync(id);

                if (existingLocation == null)
                {
                    return NotFound();
                }

                existingLocation.Name = location.Name;
                existingLocation.Description = location.Description;
                existingLocation.Region = location.Region;
                existingLocation.ImageUrl = location.ImageUrl;
                existingLocation.CategoryID = location.CategoryID;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["CategoryID"] = new SelectList(
                _context.Categories,
                "CategoryID",
                "Name",
                location.CategoryID);

            return View(location);
        }

        // GET: Locations/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var location = await _context.Locations
                .Include(l => l.Category)
                .FirstOrDefaultAsync(m => m.LocationID == id);

            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        // POST: Locations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var location = await _context.Locations.FindAsync(id);

            if (location != null)
            {
                _context.Locations.Remove(location);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}