using System.ComponentModel.DataAnnotations;

namespace EXAMMM.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // Ne pas mettre DataType.Password ici car ce n'est pas la propriété qu'on va afficher dans les formulaires.
        public string MotDePasse { get; set; }
    }
}
