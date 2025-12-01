using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PäronTEST.Data;
using PäronTEST.Models;

namespace Paron.Pages.Deliveries
{
    public class CreateModel : PageModel
    {
        private readonly PäronTEST.Data.PäronContext _context;

        public CreateModel(PäronTEST.Data.PäronContext context)
        {
            _context = context;
        }

        public SelectList ProductNames { get; set; }
        public SelectList WarehouseNames { get; set; }

        public IActionResult OnGet()
        {
            var productNames = _context.Product.Select(p => p.Name).ToList();
            ProductNames = new SelectList(productNames);

            var warehouseNames = _context.Warehouse.Select(p => p.City).ToList();
            WarehouseNames = new SelectList(warehouseNames);

            return Page();
        }

        [BindProperty]
        public Delivery Delivery { get; set; } = default!;

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Delivery.Add(Delivery);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
