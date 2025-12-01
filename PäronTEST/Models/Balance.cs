using System.ComponentModel.DataAnnotations;

namespace PäronTEST.Models
{
    public class Balance
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Produkt")]
        public string Product { get; set; }

        [Required]
        [Display(Name = "Färdigvarulager")]
        public string Warehouse { get; set; }

        [Required]
        [Range(0, 100000000)]
        [Display(Name = "Lagersaldo")]
        public int Amount { get; set; }



    }
}
