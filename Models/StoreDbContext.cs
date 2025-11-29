using Microsoft.EntityFrameworkCore;

namespace SportsStoreSln1.Models;

public class StoreDbContext : DbContext
{
    public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) {}
    
    public DbSet<Product> Products => Set<Product>();
}