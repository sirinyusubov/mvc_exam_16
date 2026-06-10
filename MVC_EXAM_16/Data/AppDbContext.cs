using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVC_EXAM_16.Models;

namespace MVC_EXAM_16.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public DbSet<Team> Teams { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options) { }
        
            
        
    }
}
