
using LeonidaLife.Data;
using LeonidaLife.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LeonidaLife.Controllers
{
    [Authorize]
    public class LeonidaActivitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LeonidaActivitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: LeonidaActivities
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var activities = _context.LeonidaActivities
                .Include(a => a.Location);

            return View(await activities.ToListAsync());
        }

        // GET: LeonidaActivities/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leonidaActivity = await _context.LeonidaActivities
                .Include(a => a.Location)
                .FirstOrDefaultAsync(a => a.ActivityID == id);

            if (leonidaActivity == null)
            {
                return NotFound();
            }

            return View(leonidaActivity);
        }

        // GET: LeonidaActivities/Create
        public IActionResult Create()
        {
            ViewData["LocationID"] = new SelectList(
                _context.Locations, "LocationID", "Name");

            return View();
        }

        // POST: LeonidaActivities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ActivityID,Name,Description,Difficulty,LocationID,ImageUrl")]
            LeonidaActivity leonidaActivity)
        {
            if (ModelState.IsValid)
            {
                _context.Add(leonidaActivity);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewData["LocationID"] = new SelectList(
                _context.Locations,
                "LocationID",
                "Name",
                leonidaActivity.LocationID);

            return View(leonidaActivity);
        }

        // GET: LeonidaActivities/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leonidaActivity = await _context.LeonidaActivities.FindAsync(id);

            if (leonidaActivity == null)
            {
                return NotFound();
            }

            ViewData["LocationID"] = new SelectList(
                _context.Locations,
                "LocationID",
                "Name",
                leonidaActivity.LocationID);

            return View(leonidaActivity);
        }

        // POST: LeonidaActivities/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("ActivityID,Name,Description,Difficulty,LocationID,ImageUrl")]
            LeonidaActivity leonidaActivity)
        {
            if (id != leonidaActivity.ActivityID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(leonidaActivity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LeonidaActivityExists(leonidaActivity.ActivityID))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["LocationID"] = new SelectList(
                _context.Locations,
                "LocationID",
                "Name",
                leonidaActivity.LocationID);

            return View(leonidaActivity);
        }

        // GET: LeonidaActivities/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leonidaActivity = await _context.LeonidaActivities
                .Include(a => a.Location)
                .FirstOrDefaultAsync(a => a.ActivityID == id);

            if (leonidaActivity == null)
            {
                return NotFound();
            }

            return View(leonidaActivity);
        }

        // POST: LeonidaActivities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var leonidaActivity = await _context.LeonidaActivities.FindAsync(id);

            if (leonidaActivity != null)
            {
                _context.LeonidaActivities.Remove(leonidaActivity);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool LeonidaActivityExists(int id)
        {
            return _context.LeonidaActivities
                .Any(a => a.ActivityID == id);
        }
    }
}