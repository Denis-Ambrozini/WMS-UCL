using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace WMS.Models
{
    public class Triage
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Produto")]
        public int ProductId { get; set; }
        public Product Product { get; set; } // Propriedade de navegação

        [Required]
        [Display(Name = "Estágio Atual")]
        public TriageStage CurrentStage { get; set; }

        [Display(Name = "Data de Início")]
        public DateTime StartDate { get; set; } = DateTime.Now;
        [Display(Name = "Data de Término")]
        public DateTime? EndDate { get; set; }

        [StringLength(500)]
        [Display(Name = "Observações")]
        public string Notes { get; set; }
    }
}
