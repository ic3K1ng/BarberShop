using Microsoft.EntityFrameworkCore;

public class BarberShopContext(DbContextOptions<BarberShopContext> options) : DbContext(options)
{
    public DbSet<BarberShop.Models.Barber> Barber { get; set; } = default!;
    
    public DbSet<BarberShop.Models.Service> Service { get; set; }
    public DbSet<BarberShop.Models.Client> Client { get; set; }
    public DbSet<BarberShop.Models.Schedule> Schedule { get; set; }
}
