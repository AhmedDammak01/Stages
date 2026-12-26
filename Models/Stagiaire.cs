using System;
using System.ComponentModel.DataAnnotations;

namespace EXAMMM.Models
{
    public class Stagiaire
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required]
        public string Prenom { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Telephone { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateNaissance { get; set; }

        public string Universite { get; set; }  
        public ICollection<Stage> Stages { get; set; } = new List<Stage>();

    }
}
