using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EXAMMM.Data;
using EXAMMM.Models;

namespace EXAMMM.Controllers
{
    public class EncadrantsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EncadrantsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Encadrants
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Encadrants.Include(e => e.Departement);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Encadrants/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var encadrant = await _context.Encadrants
                .Include(e => e.Departement)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (encadrant == null)
            {
                return NotFound();
            }

            return View(encadrant);
        }

        // GET: Encadrants/Create
        public IActionResult Create()
        {
            ViewData["Id_Dep"] = new SelectList(_context.Departements, "Id_Dep", "Nom_Dep");
            return View();
        }

        // POST: Encadrants/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nom,Numero,Email,Id_Dep")] Encadrant encadrant)
        {
            
                _context.Add(encadrant);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            
        }

        // GET: Encadrants/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var encadrant = await _context.Encadrants.FindAsync(id);
            if (encadrant == null)
            {
                return NotFound();
            }
            ViewData["Id_Dep"] = new SelectList(_context.Departements, "Id_Dep", "Nom_Dep", encadrant.Id_Dep);
            return View(encadrant);
        }

        // POST: Encadrants/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Numero,Email,Id_Dep")] Encadrant encadrant)
        {
            if (id != encadrant.Id)
            {
                return NotFound();
            }

         
                try
                {
                    _context.Update(encadrant);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EncadrantExists(encadrant.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            
            ViewData["Id_Dep"] = new SelectList(_context.Departements, "Id_Dep", "Nom_Dep", encadrant.Id_Dep);
            return View(encadrant);
        }

        // GET: Encadrants/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var encadrant = await _context.Encadrants
                .Include(e => e.Departement)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (encadrant == null)
            {
                return NotFound();
            }

            return View(encadrant);
        }

        // POST: Encadrants/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var encadrant = await _context.Encadrants.FindAsync(id);
            if (encadrant != null)
            {
                _context.Encadrants.Remove(encadrant);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EncadrantExists(int id)
        {
            return _context.Encadrants.Any(e => e.Id == id);
        }
    }
}
