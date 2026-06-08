using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data; 

public class AppDbContext : DbContext
{
    public DbSet<Team> Teams { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext>optin) : base(optin)
    {
    
    
    }
}
