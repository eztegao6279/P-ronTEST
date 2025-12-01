using Microsoft.EntityFrameworkCore;
using PäronTEST.Data;

namespace PäronTEST.Models;

// Class to seed initial data into the database
public static class SeedData
{
    // Method to initialize the database with seed data
    public static void Initialize(IServiceProvider serviceProvider)
    {
        //
        using (var context = new PäronContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<PäronContext>>()))
        {
            // Check if the context is null 
            if (context == null || context.Product == null)
            {
                // Throw an exception if the context is null
                throw new ArgumentNullException("Null PäronContext");
            }

            // Look for any products.
            if (context.Product.Any() || context.Warehouse.Any())
            {
                return;   // DB has been seeded
            }

            context.SaveChanges();
        }
    }
}