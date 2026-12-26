using Microsoft.EntityFrameworkCore;
using EXAMMM.Models;

namespace EXAMMM.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Departement> Departements { get; set; }
        public DbSet<Encadrant> Encadrants { get; set; }
        public DbSet<Stagiaire> Stagiaires { get; set; }
        public DbSet<SujetStage> SujetStages { get; set; }
        public DbSet<Stage> Stages { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }


       
    }
}