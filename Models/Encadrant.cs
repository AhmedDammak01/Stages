using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EXAMMM.Models
{
    public class Encadrant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }
        [Required]
        

       
        public string Numero { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // Clé étrangère vers Departement
        [ForeignKey("Departement")]
        public int Id_Dep { get; set; }

        // Navigation vers Departement
        public Departement Departement { get; set; }
        public ICollection<Stage> Stages { get; set; }


    }
}
