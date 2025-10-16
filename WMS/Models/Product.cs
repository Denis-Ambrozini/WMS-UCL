using System.ComponentModel.DataAnnotations;

namespace WMS.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string SKU { get; set; } // Stock Keeping Unit

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public string Location { get; set; } // Localização no armazém
    }
}
