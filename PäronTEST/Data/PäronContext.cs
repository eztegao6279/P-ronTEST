using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace PäronTEST.Data;

public class PäronContext : DbContext
{
    public PäronContext(DbContextOptions<PäronContext> options)
        : base(options)
    {
    }
    public DbSet<PäronTEST.Models.Product> Product { get; set; } = default!;
    public DbSet<PäronTEST.Models.Warehouse> Warehouse { get; set; } = default!;
    public DbSet<PäronTEST.Models.Delivery> Delivery { get; set; } = default!;
    public DbSet<PäronTEST.Models.Balance> Balance { get; set; } = default!;
}

