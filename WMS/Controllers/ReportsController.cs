using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMS.Data;
using WMS.Models;
using System.Collections.Generic;

namespace WMS.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reports
        public async Task<IActionResult> Index()
        {
            var viewModel = new ReportsViewModel
            {
                TotalProducts = await _context.Products.CountAsync(),
                TotalMovements = await _context.Movements.CountAsync(),
                TotalTriagesInProgress = await _context.Triages.CountAsync(t => t.CurrentStage != TriageStage.Concluido),
                LowStockProducts = await _context.Products.Where(p => p.Quantity < 10).ToListAsync(), // Produtos com menos de 10 unidades
                RecentMovements = await _context.Movements.OrderByDescending(m => m.MovementDate).Take(10).Include(m => m.Product).ToListAsync(), // 10 últimas movimentações
                TriageStageCounts = await _context.Triages
                    .GroupBy(t => t.CurrentStage)
                    .Select(g => new { Stage = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.Stage, x => x.Count)
            };

            return View(viewModel);
        }
    }
}
