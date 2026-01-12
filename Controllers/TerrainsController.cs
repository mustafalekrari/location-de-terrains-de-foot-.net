using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using terrain.Data;
using terrain.Models;

namespace terrain.Controllers
{
    public class TerrainsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TerrainsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Terrains
        public async Task<IActionResult> Index()
        {
            List<Terrain> terrains;
            
            if (User.IsInRole("Admin"))
            {
                // Admin voit tous les terrains
                terrains = await _context.Terrains.ToListAsync();
            }
            else
            {
                // Les utilisateurs normaux ne voient que les terrains actifs
                terrains = await _context.Terrains.Where(t => t.IsActive).ToListAsync();
            }
            
            return View(terrains);
        }

        // GET: Terrains/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var terrain = await _context.Terrains.FirstOrDefaultAsync(m => m.Id == id);
            if (terrain == null)
                return NotFound();

            return View(terrain);
        }

        // GET: Terrains/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Terrains/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Name,Description,Location,PricePerHour,Capacity")] Terrain terrain)
        {
            if (ModelState.IsValid)
            {
                _context.Add(terrain);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terrain);
        }

        // GET: Terrains/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var terrain = await _context.Terrains.FindAsync(id);
            if (terrain == null)
                return NotFound();

            return View(terrain);
        }

        // POST: Terrains/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Location,PricePerHour,Capacity,IsActive")] Terrain terrain)
        {
            if (id != terrain.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(terrain);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TerrainExists(terrain.Id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(terrain);
        }

        // GET: Terrains/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var terrain = await _context.Terrains.FirstOrDefaultAsync(m => m.Id == id);
            if (terrain == null)
                return NotFound();

            return View(terrain);
        }

        // POST: Terrains/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var terrain = await _context.Terrains.FindAsync(id);
            if (terrain != null)
            {
                terrain.IsActive = false;
                _context.Update(terrain);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool TerrainExists(int id)
        {
            return _context.Terrains.Any(e => e.Id == id);
        }
    }
}
