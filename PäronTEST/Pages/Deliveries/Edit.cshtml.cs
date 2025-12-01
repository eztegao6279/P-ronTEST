using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PäronTEST.Data;
using PäronTEST.Models;

namespace Paron.Pages.Deliveries
{
    public class EditModel : PageModel
    {
        private readonly PäronTEST.Data.PäronContext _context;

        public EditModel(PäronTEST.Data.PäronContext context)
        {
            _context = context;
        }

        public SelectList ProductNames { get; set; }
        public SelectList WarehouseNames { get; set; }

        [BindProperty]
        public Delivery Delivery { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var delivery =  await _context.Delivery.FirstOrDefaultAsync(m => m.Id == id);
            if (delivery == null)
            {
                return NotFound();
            }

            PopulateDropdowns();

            Delivery = delivery;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return Page();
            }

            _context.Attach(Delivery).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DeliveryExists(Delivery.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool DeliveryExists(int id)
        {
            return _context.Delivery.Any(e => e.Id == id);
        }

        private void PopulateDropdowns()
        {
            // Populate product dropdown
            var productNames = _context.Product.Select(p => p.Name).ToList();
            ProductNames = new SelectList(productNames);

            // Populate warehouse dropdown
            var warehouseNames = _context.Warehouse.Select(p => p.City).ToList();
            WarehouseNames = new SelectList(warehouseNames);
        }
    }
}
