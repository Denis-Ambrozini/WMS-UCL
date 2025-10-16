using System;
using System.ComponentModel.DataAnnotations;

namespace WMS.Models
{
    public class Triage
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; } // Propriedade de navegação

        [Required]
        public TriageStage CurrentStage { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }
    }
}
