using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EXAMMM.Models
{
    public class SujetStage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Titre { get; set; }

        public string Description { get; set; }

        public string Technologies { get; set; }

        [ForeignKey("Departement")]
        public int DepartementId { get; set; }


        // Navigation vers Departement
        public Departement Departement { get; set; }
        public ICollection<Stage> Stages { get; set; }


    }
}
