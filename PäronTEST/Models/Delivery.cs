using System.ComponentModel.DataAnnotations;

namespace PäronTEST.Models
{
    public class Delivery
    {
        public int Id { get; set; }

        [Display(Name = "Datum")]
        [DataType(DataType.Date)]
        public DateTime? Date { get; set; }

        [Required]
        [Display(Name = "Produkt")]
        public string Product { get; set; }

        [Required]
        [Display(Name = "Till/från")]
        public string Warehouse { get; set; }

        [Required]
        [Range(-100000000, 100000000)]
        [Display(Name = "Antal")]
        public int Amount { get; set; }

        [StringLength(5000, MinimumLength = 3)]
        [Display(Name = "Notering")]
        public string? Note { get; set; }



    }
}
