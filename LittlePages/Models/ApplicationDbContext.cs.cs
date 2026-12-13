
using Microsoft.EntityFrameworkCore;

namespace LittlePages.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Memory> Memories { get; set; }
    }
}
