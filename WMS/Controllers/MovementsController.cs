using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;

namespace WMS.Controllers
{
    public class MovementsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovementsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Movements
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movements.Include(m => m.Product);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movements/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movement = await _context.Movements
                .Include(m => m.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movement == null)
            {
                return NotFound();
            }

            return View(movement);
        }

        // GET: Movements/Create
        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name");
            return View();
        }

        // POST: Movements/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductId,Type,Quantity,MovementDate,Notes")] Movement movement)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.Products.FindAsync(movement.ProductId);
                if (product == null)
                {
                    ModelState.AddModelError("ProductId", "Produto não encontrado.");
                    ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", movement.ProductId);
                    return View(movement);
                }

                if (movement.Type == MovementType.Entry)
                {
                    product.Quantity += movement.Quantity;
                }
                else // MovementType.Exit
                {
                    if (product.Quantity < movement.Quantity)
                    {
                        ModelState.AddModelError("Quantity", "Quantidade em estoque insuficiente para saída.");
                        ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", movement.ProductId);
                        return View(movement);
                    }
                    product.Quantity -= movement.Quantity;
                }

                _context.Add(movement);
                _context.Update(product); // Atualiza a quantidade do produto
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", movement.ProductId);
            return View(movement);
        }

        // GET: Movements/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movement = await _context.Movements.FindAsync(id);
            if (movement == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", movement.ProductId);
            return View(movement);
        }

        // POST: Movements/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ProductId,Type,Quantity,MovementDate,Notes")] Movement movement)
        {
            if (id != movement.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Para simplificar, não ajustaremos o estoque na edição de movimentação.
                    // Em um sistema real, seria necessário reverter a movimentação original e aplicar a nova.
                    _context.Update(movement);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovementExists(movement.Id))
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
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", movement.ProductId);
            return View(movement);
        }

        // GET: Movements/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movement = await _context.Movements
                .Include(m => m.Product)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movement == null)
            {
                return NotFound();
            }

            return View(movement);
        }

        // POST: Movements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movement = await _context.Movements.FindAsync(id);
            if (movement != null)
            {
                // Ao deletar uma movimentação, é crucial reverter o impacto no estoque do produto.
                var product = await _context.Products.FindAsync(movement.ProductId);
                if (product != null)
                {
                    if (movement.Type == MovementType.Entry)
                    {
                        product.Quantity -= movement.Quantity;
                    }
                    else // MovementType.Exit
                    {
                        product.Quantity += movement.Quantity;
                    }
                    _context.Update(product);
                }
                _context.Movements.Remove(movement);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovementExists(int id)
        {
            return _context.Movements.Any(e => e.Id == id);
        }
    }
}
