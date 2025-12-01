using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PäronTEST.Data;
using PäronTEST.Models;

namespace Paron.Pages.Deliveries
{
    public class DetailsModel : PageModel
    {
        private readonly PäronTEST.Data.PäronContext _context;

        public DetailsModel(PäronTEST.Data.PäronContext context)
        {
            _context = context;
        }

        public Delivery Delivery { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var delivery = await _context.Delivery.FirstOrDefaultAsync(m => m.Id == id);
            if (delivery == null)
            {
                return NotFound();
            }
            else
            {
                Delivery = delivery;
            }
            return Page();
        }
    }
}
