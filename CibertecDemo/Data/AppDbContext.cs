using CibertecDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace CibertecDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones)
        {
        }

        public DbSet<Producto> Productos { get; set; }
    }
}
