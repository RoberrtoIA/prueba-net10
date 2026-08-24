using Microsoft.EntityFrameworkCore;
using PruebaTecnicaAPI.Models;

namespace PruebaTecnicaAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Estas propiedades representan las tablas que se crearán en SQL Server
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Tarea> Tareas { get; set; }
    }
}
