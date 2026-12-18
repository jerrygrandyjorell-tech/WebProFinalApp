using Microsoft.EntityFrameworkCore;
using WebProFinalApp.Models;

namespace WebProFinalApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Item> Items => Set<Item>();
}