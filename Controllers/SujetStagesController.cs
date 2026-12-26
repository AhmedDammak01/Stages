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
    public class SujetStagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SujetStagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SujetStages
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.SujetStages.Include(s => s.Departement);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: SujetStages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sujetStage = await _context.SujetStages
                .Include(s => s.Departement)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sujetStage == null)
            {
                return NotFound();
            }

            return View(sujetStage);
        }

        // GET: SujetStages/Create
        public IActionResult Create()
        {
            ViewData["DepartementId"] = new SelectList(_context.Departements, "Id_Dep", "Nom_Dep");
            return View();
        }

        // POST: SujetStages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Titre,Description,Technologies,DepartementId")] SujetStage sujetStage)
        {
            
                _context.Add(sujetStage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            
            ViewData["DepartementId"] = new SelectList(_context.Departements, "Id_Dep", "Nom_Dep", sujetStage.DepartementId);
            return View(sujetStage);
        }

        // GET: SujetStages/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sujetStage = await _context.SujetStages.FindAsync(id);
            if (sujetStage == null)
            {
                return NotFound();
            }
            ViewData["DepartementId"] = new SelectList(_context.Departements, "Id_Dep", "Nom_Dep", sujetStage.DepartementId);
            return View(sujetStage);
        }

        // POST: SujetStages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titre,Description,Technologies,DepartementId")] SujetStage sujetStage)
        {
            if (id != sujetStage.Id)
            {
                return NotFound();
            }

            
                try
                {
                    _context.Update(sujetStage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SujetStageExists(sujetStage.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            
            ViewData["DepartementId"] = new SelectList(_context.Departements, "Id_Dep", "Nom_Dep", sujetStage.DepartementId);
            return View(sujetStage);
        }

        // GET: SujetStages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sujetStage = await _context.SujetStages
                .Include(s => s.Departement)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sujetStage == null)
            {
                return NotFound();
            }

            return View(sujetStage);
        }

        // POST: SujetStages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sujetStage = await _context.SujetStages.FindAsync(id);
            if (sujetStage != null)
            {
                _context.SujetStages.Remove(sujetStage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SujetStageExists(int id)
        {
            return _context.SujetStages.Any(e => e.Id == id);
        }
    }
}
