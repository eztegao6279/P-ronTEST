using System.ComponentModel.DataAnnotations;

namespace PäronTEST.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        [Display(Name = "Produktnummer")]
        public string ProductNumber { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        [Display(Name = "Benämning")]
        public string Name { get; set; }

        [Required]
        [Range(1, 1000000)]
        [Display(Name = "Pris")]
        public int Price { get; set; }

    }
}
