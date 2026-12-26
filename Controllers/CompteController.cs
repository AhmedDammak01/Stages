using Microsoft.AspNetCore.Mvc;
using EXAMMM.Data;
using EXAMMM.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace EXAMMM.Controllers
{
    public class CompteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CompteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Compte/Inscription
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Inscription()
        {
            return View();
        }

        // POST: /Compte/Inscription
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Inscription(Utilisateur utilisateur)
        {
            if (ModelState.IsValid)
            {
                var exists = _context.Utilisateurs.Any(u => u.Email == utilisateur.Email);
                if (exists)
                {
                    ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                    return View(utilisateur);
                }

                _context.Add(utilisateur);
                await _context.SaveChangesAsync();
                return RedirectToAction("Connexion");
            }

            return View(utilisateur);
        }

        // GET: /Compte/Connexion
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Connexion()
        {
            return View();
        }

        // POST: /Compte/Connexion
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Connexion(string email, string motDePasse)
        {
            var utilisateur = _context.Utilisateurs
                .FirstOrDefault(u => u.Email == email && u.MotDePasse == motDePasse);

            if (utilisateur == null)
            {
                ViewBag.Erreur = "Email ou mot de passe incorrect.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, utilisateur.Nom),
                new Claim(ClaimTypes.Email, utilisateur.Email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            // Après connexion, redirection vers l’accueil
            return RedirectToAction("Index", "Home");
        }

        // GET: /Compte/Deconnexion
        public async Task<IActionResult> Deconnexion()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Connexion");
        }
    }
}
