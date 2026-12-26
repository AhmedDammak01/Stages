using System.ComponentModel.DataAnnotations;

namespace EXAMMM.Models
{
    public class Departement
    {
        [Key]
        public int Id_Dep { get; set; }

        [Required]
        public string Nom_Dep { get; set; }

        public string ChefDepartement { get; set; } // Nouveau champ ajouté

        public ICollection<Encadrant> Encadrants { get; set; }=new List<Encadrant>();
        public ICollection<SujetStage> SujetStages { get; set; } = new List<SujetStage>();

    }
}
