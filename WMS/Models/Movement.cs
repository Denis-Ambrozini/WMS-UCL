using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace WMS.Models
{
    public enum MovementType
    {
        [Display(Name = "Entrada")]
        Entry, // Entrada
        [Display(Name = "Saída")]
        Exit   // Saída
    }

    public class Movement
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Produto")]
        public int ProductId { get; set; }
        public Product Product { get; set; } // Propriedade de navegação

        [Required]
        [Display(Name = "Tipo")]
        public MovementType Type { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        [Display(Name = "Quantidade")]
        public int Quantity { get; set; }

        [Display(Name = "Data da Movimentação")]
        public DateTime MovementDate { get; set; } = DateTime.Now;

        [StringLength(255)]
        [Display(Name = "Observações")]
        public string Notes { get; set; }
    }
}
