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
    public class DocumentosDefinitivosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DocumentosDefinitivosController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Authorize]
        // GET: DocumentosDefinitivos
        public async Task<IActionResult> Index()
        {
            return View(await _context.DocumentosDefinitivos.ToListAsync());
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentosDefinitivos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentosDefinitivos = await _context.DocumentosDefinitivos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentosDefinitivos == null)
            {
                return NotFound();
            }

            return View(documentosDefinitivos);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentosDefinitivos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DocumentosDefinitivos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DatadeCriacao,DataDeUpload,NomeDoArquivo,CaminhoDoArquivo,TipoDeArquivo,ResponsavelPeloArquivo,tempoDeArmazenamento")] DocumentosDefinitivos documentosDefinitivos)
        {
            if (ModelState.IsValid)
            {
                _context.Add(documentosDefinitivos);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documentosDefinitivos);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentosDefinitivos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentosDefinitivos = await _context.DocumentosDefinitivos.FindAsync(id);
            if (documentosDefinitivos == null)
            {
                return NotFound();
            }
            return View(documentosDefinitivos);
        }

        // POST: DocumentosDefinitivos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DatadeCriacao,DataDeUpload,NomeDoArquivo,CaminhoDoArquivo,TipoDeArquivo,ResponsavelPeloArquivo,tempoDeArmazenamento")] DocumentosDefinitivos documentosDefinitivos)
        {
            if (id != documentosDefinitivos.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(documentosDefinitivos);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentosDefinitivosExists(documentosDefinitivos.Id))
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
            return View(documentosDefinitivos);
        }
        [Authorize(Roles = "Admin")]
        // GET: DocumentosDefinitivos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentosDefinitivos = await _context.DocumentosDefinitivos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentosDefinitivos == null)
            {
                return NotFound();
            }

            return View(documentosDefinitivos);
        }

        // POST: DocumentosDefinitivos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var documentosDefinitivos = await _context.DocumentosDefinitivos.FindAsync(id);
            if (documentosDefinitivos != null)
            {
                _context.DocumentosDefinitivos.Remove(documentosDefinitivos);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DocumentosDefinitivosExists(int id)
        {
            return _context.DocumentosDefinitivos.Any(e => e.Id == id);
        }
    }
}
