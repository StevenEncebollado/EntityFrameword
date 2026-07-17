namespace Desafio.Models
{
    // Modelo Curso: representa la tabla "Cursos" en la base de datos AcademiaDB.
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Profesor { get; set; } = string.Empty;
        public int CreditosAcademicos { get; set; }

        // Usada en el reto opcional (filtrar solo cursos activos).
        public bool Activo { get; set; } = true;
    }
}
