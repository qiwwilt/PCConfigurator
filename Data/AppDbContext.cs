 using Microsoft.EntityFrameworkCore;
using PCConfiguratorAPI.Models;

namespace PCConfiguratorAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Component> Components => Set<Component>();
    public DbSet<PCBuild> PCBuilds => Set<PCBuild>();
    public DbSet<User> Users => Set<User>();
}