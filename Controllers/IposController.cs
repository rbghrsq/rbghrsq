using IpoFormPrinting.Data;
using IpoFormPrinting.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IpoFormPrinting.Controllers
{
    public class IposController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IposController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ipos
        public async Task<IActionResult> Index()
        {
            return View(await _context.Ipos.ToListAsync());
        }

        // GET: Ipos/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null) return NotFound();

            var ipo = await _context.Ipos.FirstOrDefaultAsync(m => m.Id == id);
            if (ipo == null) return NotFound();

            return View(ipo);
        }

        // GET: Ipos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ipos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IpoNam,ScriptCode,MinQty,BidPrice,BidAmt,MaxLot,BidStDate,BidEndDate")] Ipo ipo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ipo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ipo);
        }

        // GET: Ipos/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null) return NotFound();

            var ipo = await _context.Ipos.FindAsync(id);
            if (ipo == null) return NotFound();

            return View(ipo);
        }

        // POST: Ipos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("Id,IpoNam,ScriptCode,MinQty,BidPrice,BidAmt,MaxLot,BidStDate,BidEndDate")] Ipo ipo)
        {
            if (id != ipo.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ipo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IpoExists(ipo.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(ipo);
        }

        // GET: Ipos/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null) return NotFound();

            var ipo = await _context.Ipos.FirstOrDefaultAsync(m => m.Id == id);
            if (ipo == null) return NotFound();

            return View(ipo);
        }

        // POST: Ipos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var ipo = await _context.Ipos.FindAsync(id);
            if (ipo != null)
            {
                _context.Ipos.Remove(ipo);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool IpoExists(decimal id)
        {
            return _context.Ipos.Any(e => e.Id == id);
        }
    }
}
