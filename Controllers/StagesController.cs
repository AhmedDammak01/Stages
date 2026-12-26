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
    public class StagesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Stages
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Stages.Include(s => s.Encadrant).Include(s => s.Stagiaire).Include(s => s.SujetStage);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Stages/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stage = await _context.Stages
                .Include(s => s.Encadrant)
                .Include(s => s.Stagiaire)
                .Include(s => s.SujetStage)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stage == null)
            {
                return NotFound();
            }

            return View(stage);
        }

        // GET: Stages/Create
        public IActionResult Create()
        {
            ViewData["EncadrantId"] = new SelectList(_context.Encadrants, "Id", "Nom");
            ViewData["StagiaireId"] = new SelectList(_context.Stagiaires, "Id", "Nom");
            ViewData["SujetStageId"] = new SelectList(_context.SujetStages, "Id", "Titre");
            return View();
        }

        // POST: Stages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SujetStageId,StagiaireId,EncadrantId,DateDebut,DateFin")] Stage stage)
        {
           
                _context.Add(stage);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            
            ViewData["EncadrantId"] = new SelectList(_context.Encadrants, "Id", "Nom", stage.EncadrantId);
            ViewData["StagiaireId"] = new SelectList(_context.Stagiaires, "Id", "Nom", stage.StagiaireId);
            ViewData["SujetStageId"] = new SelectList(_context.SujetStages, "Id", "Titre", stage.SujetStageId);
            return View(stage);
        }

        // GET: Stages/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stage = await _context.Stages.FindAsync(id);
            if (stage == null)
            {
                return NotFound();
            }
            ViewData["EncadrantId"] = new SelectList(_context.Encadrants, "Id", "Nom", stage.EncadrantId);
            ViewData["StagiaireId"] = new SelectList(_context.Stagiaires, "Id", "Nom", stage.StagiaireId);
            ViewData["SujetStageId"] = new SelectList(_context.SujetStages, "Id", "Titre", stage.SujetStageId);
            return View(stage);
        }

        // POST: Stages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SujetStageId,StagiaireId,EncadrantId,DateDebut,DateFin")] Stage stage)
        {
            if (id != stage.Id)
            {
                return NotFound();
            }

           
                try
                {
                    _context.Update(stage);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StageExists(stage.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            
            ViewData["EncadrantId"] = new SelectList(_context.Encadrants, "Id", "Nom", stage.EncadrantId);
            ViewData["StagiaireId"] = new SelectList(_context.Stagiaires, "Id", "Email", stage.StagiaireId);
            ViewData["SujetStageId"] = new SelectList(_context.SujetStages, "Id", "Titre", stage.SujetStageId);
            return View(stage);
        }

        // GET: Stages/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stage = await _context.Stages
                .Include(s => s.Encadrant)
                .Include(s => s.Stagiaire)
                .Include(s => s.SujetStage)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (stage == null)
            {
                return NotFound();
            }

            return View(stage);
        }

        // POST: Stages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stage = await _context.Stages.FindAsync(id);
            if (stage != null)
            {
                _context.Stages.Remove(stage);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StageExists(int id)
        {
            return _context.Stages.Any(e => e.Id == id);
        }
    }
}
