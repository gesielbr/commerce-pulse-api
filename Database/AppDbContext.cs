using Microsoft.EntityFrameworkCore;
using commerce_pulse_api.Models;

namespace commerce_pulse_api.Database;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; }
}