using Microsoft.EntityFrameworkCore;
using Desafio.Models;
using Desafio.Utils;

namespace Desafio.Data
{
    // DbContext del desafio: mismo patron que BibliotecaContext, pero para
    // la entidad Curso. Ya viene completo: el desafio se resuelve en el Service.
    public class AcademiaContext : DbContext
    {
        public DbSet<Curso> Cursos { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(DatabaseHelper.ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Curso>(entidad =>
            {
                entidad.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
                entidad.Property(c => c.Profesor).IsRequired().HasMaxLength(150);
            });
        }
    }
}
