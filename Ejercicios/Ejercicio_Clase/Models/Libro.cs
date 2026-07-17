namespace EjercicioClase.Models
{
    // El modelo (o "entidad") es una clase C# simple (POCO: Plain Old CLR Object).
    // Entity Framework Core la usa como plantilla para crear y leer filas de la
    // tabla "Libros". Por convencion, cada propiedad publica se traduce en una
    // columna del mismo nombre.
    public class Libro
    {
        // "Id" es reconocido automaticamente por EF Core como clave primaria (PK)
        // y se configura como autoincremental (IDENTITY) en SQL Server.
        public int Id { get; set; }

        // Columna Titulo.
        public string Titulo { get; set; } = string.Empty;

        // Columna Autor.
        public string Autor { get; set; } = string.Empty;

        // Columna AnioPublicacion (tipo entero).
        public int AnioPublicacion { get; set; }
    }
}
