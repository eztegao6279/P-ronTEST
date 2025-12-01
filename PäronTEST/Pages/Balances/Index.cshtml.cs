using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PäronTEST.Data;
using PäronTEST.Models;

namespace PäronTEST.Pages.Balances
{
    public class IndexModel : PageModel
    {
        private readonly PäronTEST.Data.PäronContext _context;

        public IndexModel(PäronTEST.Data.PäronContext context)
        {
            _context = context;
        }

        public IList<Balance> Balance { get;set; } = default!;

        public string CurrentSort { get; set; }
        public string ProductSort { get; set; }
        public string WarehouseSort { get; set; }
        public string AmountSort { get; set; }

        public async Task OnGetAsync(string sortOrder)
        {
            // Set the default sort order
            CurrentSort = sortOrder ?? "product_asc";

            // Configure the sort order for each column
            ProductSort = CurrentSort == "product_asc" ? "product_desc" : "product_asc";
            WarehouseSort = CurrentSort == "warehouse_asc" ? "warehouse_desc" : "warehouse_asc";
            AmountSort = CurrentSort == "amount_asc" ? "amount_desc" : "amount_asc";

            // Query your data
            var query = _context.Delivery
                .GroupBy(d => new { d.Product, d.Warehouse })
                .Select(group => new Balance
                {
                    Product = group.Key.Product,
                    Warehouse = group.Key.Warehouse,
                    Amount = group.Sum(d => d.Amount)
                });

            // Apply sorting based on the selected column
            query = CurrentSort switch
            {
                "product_desc" => query.OrderByDescending(b => b.Product),
                "warehouse_asc" => query.OrderBy(b => b.Warehouse),
                "warehouse_desc" => query.OrderByDescending(b => b.Warehouse),
                "amount_asc" => query.OrderBy(b => b.Amount),
                "amount_desc" => query.OrderByDescending(b => b.Amount),
                _ => query.OrderBy(b => b.Product), // Default sorting
            };

            // Execute the query and get the results
            Balance = await query.ToListAsync();
        }

    }
}
