using IpoFormPrinting.Models;
using Microsoft.EntityFrameworkCore;

namespace IpoFormPrinting.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Ipo> Ipos { get; set; }
    }
}
