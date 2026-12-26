using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EXAMMM.Models
{
    public class Stage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SujetStageId { get; set; }

        [ForeignKey("SujetStageId")]
        public SujetStage SujetStage { get; set; }

        [Required]
        public int StagiaireId { get; set; }

        [ForeignKey("StagiaireId")]
        public Stagiaire Stagiaire { get; set; }

        [Required]
        public int EncadrantId { get; set; }  

        [ForeignKey("EncadrantId")]
        public Encadrant Encadrant { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateDebut { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateFin { get; set; }
       

    }
}
