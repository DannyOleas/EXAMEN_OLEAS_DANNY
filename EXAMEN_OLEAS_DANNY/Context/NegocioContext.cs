using Microsoft.EntityFrameworkCore;

namespace NegociosConsoleApp
{
    public class NegociosContext : DbContext
    {
        public DbSet<Negocio> Negocios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-KMO1NTH;Database=NEGOCIOS;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}