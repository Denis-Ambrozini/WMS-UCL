using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;

namespace WMS.Controllers
{
    public class TriagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TriagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Triages
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Triages.Include(t => t.Product);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Triages/Kanban
        public async Task<IActionResult> Kanban()
        {
            var triages = await _context.Triages.Include(t => t.Product).ToListAsync();
            return View(triages);
        }

        // POST: Triages/MoveStage/5?nextStage=1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveStage(int id, TriageStage nextStage)
        {
            var triage = await _context.Triages.FindAsync(id);
            if (triage == null)
            {
                return NotFound();
            }

            triage.CurrentStage = nextStage;
            if (nextStage == TriageStage.Concluido)
            {
                triage.EndDate = DateTime.Now;
            }
            _context.Update(triage);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Kanban));
        }

        // GET: Triages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var triage = await _context.Triages
                .Include(t => t.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (triage == null)
            {
                return NotFound();
            }

            return View(triage);
        }

        // GET: Triages/Create
        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name");
            return View();
        }

        // POST: Triages/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductId,CurrentStage,StartDate,EndDate,Notes")] Triage triage)
        {
            if (ModelState.IsValid)
            {
                _context.Add(triage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", triage.ProductId);
            return View(triage);
        }

        // GET: Triages/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var triage = await _context.Triages.FindAsync(id);
            if (triage == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", triage.ProductId);
            return View(triage);
        }

        // POST: Triages/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,CurrentStage,StartDate,EndDate,Notes")] Triage triage)
        {
            if (id != triage.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(triage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TriageExists(triage.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", triage.ProductId);
            return View(triage);
        }

        // GET: Triages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var triage = await _context.Triages
                .Include(t => t.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (triage == null)
            {
                return NotFound();
            }

            return View(triage);
        }

        // POST: Triages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var triage = await _context.Triages.FindAsync(id);
            if (triage != null)
            {
                _context.Triages.Remove(triage);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TriageExists(int id)
        {
            return _context.Triages.Any(e => e.Id == id);
        }
    }
}
