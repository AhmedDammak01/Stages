using Microsoft.AspNetCore.Mvc;
using EXAMMM.Models;
using EXAMMM.DAO;
using EXAMMM.Data; // pour ApplicationDbContext

namespace EXAMMM.Controllers
{
    public class StagiaireController : Controller
    {
        private readonly StagiaireDAO _dao;

        // Injection de ApplicationDbContext via le constructeur
        public StagiaireController(IConfiguration configuration)
        {
            _dao = new StagiaireDAO(configuration);
        }

        // Affiche la liste des stagiaires
        public IActionResult Index()
        {
            var list = _dao.GetAll();
            return View(list);
        }

        // Affiche le formulaire de création
        public IActionResult Create()
        {
            return View();
        }

        // Reçoit la soumission du formulaire de création
        [HttpPost]
        public IActionResult Create(Stagiaire s)
        {
            if (ModelState.IsValid)
            {
                _dao.Add(s);
                return RedirectToAction("Index");
            }
            return View(s);
        }

        // Affiche le formulaire d'édition
        public IActionResult Edit(int id)
        {
            var s = _dao.GetById(id);
            if (s == null)
                return NotFound();

            return View(s);
        }

        // Reçoit la soumission du formulaire d'édition
        [HttpPost]
        public IActionResult Edit(Stagiaire s)
        {
            if (ModelState.IsValid)
            {
                _dao.Update(s);
                return RedirectToAction("Index");
            }
            return View(s);
        }

        // Affiche la confirmation de suppression
        public IActionResult Delete(int id)
        {
            var s = _dao.GetById(id);
            if (s == null)
                return NotFound();

            return View(s);
        }

        // Reçoit la confirmation de suppression
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _dao.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
