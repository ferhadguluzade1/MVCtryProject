using Azure;
using Microsoft.Build.Tasks.Deployment.Bootstrapper;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace MVCAdminCrud.DAL
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        
        
        
        
       

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}