using Microsoft.EntityFrameworkCore;
using EjercicioClase.Models;
using EjercicioClase.Utils;

namespace EjercicioClase.Data
{
    // El DbContext es el componente central de Entity Framework Core.
    // Representa una "sesion" con la base de datos: abre y gestiona la conexion,
    // traduce las operaciones LINQ a SQL, y rastrea los cambios de las entidades
    // hasta que se llama a SaveChanges().
    public class BibliotecaContext : DbContext
    {
        // Un DbSet<T> representa una tabla (o vista) dentro de la base de datos.
        // A traves de "Libros" se consultan e insertan registros de la tabla
        // "Libros" sin escribir SQL manualmente.
        public DbSet<Libro> Libros { get; set; } = null!;

        // OnConfiguring define COMO se conecta el contexto a la base de datos:
        // que proveedor usar (SQL Server, en este caso) y la cadena de conexion.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(DatabaseHelper.ConnectionString);
        }

        // OnModelCreating permite ajustar detalles del mapeo entre clases y tablas.
        // Para este ejemplo introductorio solo restringimos longitudes de texto.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Libro>(entidad =>
            {
                entidad.Property(l => l.Titulo).IsRequired().HasMaxLength(200);
                entidad.Property(l => l.Autor).IsRequired().HasMaxLength(150);
            });
        }
    }
}
