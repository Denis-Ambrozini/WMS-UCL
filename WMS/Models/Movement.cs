using System;
using System.ComponentModel.DataAnnotations;

namespace WMS.Models
{
    public enum MovementType
    {
        Entry, // Entrada
        Exit   // Saída
    }

    public class Movement
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product Product { get; set; } // Propriedade de navegação

        [Required]
        public MovementType Type { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        public DateTime MovementDate { get; set; } = DateTime.Now;

        [StringLength(255)]
        public string Notes { get; set; }
    }
}
