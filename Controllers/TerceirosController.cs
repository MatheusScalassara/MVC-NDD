using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVC_NDD.Data;
using MVC_NDD.Models;

namespace MVC_NDD.Controllers
{
    public class TerceirosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TerceirosController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        // GET: Terceiros
        public async Task<IActionResult> Index()
        {
            return View(await _context.Terceiros.ToListAsync());
        }
        [Authorize(Roles = "Admin")]
        // GET: Terceiros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiros = await _context.Terceiros
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiros == null)
            {
                return NotFound();
            }

            return View(terceiros);
        }
        [Authorize(Roles = "Admin")]
        // GET: Terceiros/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Terceiros/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,razaoSocial,cnpj,entidade")] Terceiros terceiros)
        {
            if (ModelState.IsValid)
            {
                _context.Add(terceiros);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(terceiros);
        }
        [Authorize(Roles = "Admin")]
        // GET: Terceiros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiros = await _context.Terceiros.FindAsync(id);
            if (terceiros == null)
            {
                return NotFound();
            }
            return View(terceiros);
        }

        // POST: Terceiros/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,razaoSocial,cnpj,entidade")] Terceiros terceiros)
        {
            if (id != terceiros.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(terceiros);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TerceirosExists(terceiros.Id))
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
            return View(terceiros);
        }
        [Authorize(Roles = "Admin")]
        // GET: Terceiros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terceiros = await _context.Terceiros
                .FirstOrDefaultAsync(m => m.Id == id);
            if (terceiros == null)
            {
                return NotFound();
            }

            return View(terceiros);
        }

        // POST: Terceiros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var terceiros = await _context.Terceiros.FindAsync(id);
            if (terceiros != null)
            {
                _context.Terceiros.Remove(terceiros);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TerceirosExists(int id)
        {
            return _context.Terceiros.Any(e => e.Id == id);
        }
    }
}
