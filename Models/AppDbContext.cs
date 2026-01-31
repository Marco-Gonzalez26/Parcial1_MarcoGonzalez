using Microsoft.EntityFrameworkCore;
using Parcial1_MarcoGonzalez.Models;

namespace Parcial1_MarcoGonzalez.Models
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Cliente> Cliente { get; set; } = default!;
        public DbSet<Vehiculo> Vehiculo { get; set; } = default!;
        public DbSet<Alquiler> Alquiler { get; set; } = default!;
        



    }
}
