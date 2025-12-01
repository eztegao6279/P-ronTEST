using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PäronTEST.Data;
using PäronTEST.Models;

namespace PäronTEST.Pages.Warehouses
{
    public class DetailsModel : PageModel
    {
        private readonly PäronTEST.Data.PäronContext _context;

        public DetailsModel(PäronTEST.Data.PäronContext context)
        {
            _context = context;
        }

        public Warehouse Warehouse { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var warehouse = await _context.Warehouse.FirstOrDefaultAsync(m => m.Id == id);
            if (warehouse == null)
            {
                return NotFound();
            }
            else
            {
                Warehouse = warehouse;
            }
            return Page();
        }
    }
}
