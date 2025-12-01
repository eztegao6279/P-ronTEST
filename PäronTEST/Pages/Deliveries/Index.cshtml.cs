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
    public class IndexModel : PageModel
    {
        private readonly PäronTEST.Data.PäronContext _context;

        public IndexModel(PäronTEST.Data.PäronContext context)
        {
            _context = context;
        }

        public IList<Delivery> Delivery { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Delivery = await _context.Delivery.ToListAsync();
        }
    }
}
