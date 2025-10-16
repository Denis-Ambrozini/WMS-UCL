using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace WMS.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nome")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "SKU")]
        public string SKU { get; set; } // Stock Keeping Unit

        [Range(0, int.MaxValue)]
        [Display(Name = "Quantidade")]
        public int Quantity { get; set; }

        [Required]
        [Display(Name = "Localização")]
        public string Location { get; set; } // Localização no armazém

        [Display(Name = "Quantidade Mínima")]
        [Range(0, int.MaxValue)]
        public int MinimumQuantity { get; set; }
    }
}
