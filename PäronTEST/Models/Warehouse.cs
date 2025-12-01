using System.ComponentModel.DataAnnotations;

namespace PäronTEST.Models
{
    // Model class representing the Warehouse entity
    public class Warehouse
    {
        // Unique identifier for the Warehouse
        public int Id { get; set; }

        [Required]
        [Range(1, 10000)]
        [Display(Name = "Lagernummer")]

        // Warehouse number with validation 
        public int WarehouseNumber { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        [Display(Name = "Stad")]
        public string City { get; set; }



    }
}
