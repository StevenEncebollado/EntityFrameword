namespace EjercicioClase.Utils
{
    // Centraliza la cadena de conexion en un solo lugar, en vez de tenerla
    // "quemada" (hardcodeada) directamente dentro del DbContext.
    // Esto facilita cambiarla (por ejemplo, para usar otro servidor) sin tocar
    // la clase que hereda de DbContext.
    public static class DatabaseHelper
    {
        public static string ConnectionString =>
            "Server=(localdb)\\mssqllocaldb;Database=BibliotecaDB;Trusted_Connection=True;";
    }
}
