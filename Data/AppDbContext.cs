using Microsoft.EntityFrameworkCore;
using TestforMemory.Model;

namespace TestforMemory.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Employee> Employees { get; set; } = null!;
    public DbSet<User> Users { get; set; }
}
