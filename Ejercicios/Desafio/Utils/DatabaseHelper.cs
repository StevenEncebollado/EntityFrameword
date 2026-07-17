namespace Desafio.Utils
{
    // Centraliza la cadena de conexion, igual que en el ejercicio guiado.
    public static class DatabaseHelper
    {
        public static string ConnectionString =>
            "Server=(localdb)\\mssqllocaldb;Database=AcademiaDB;Trusted_Connection=True;";
    }
}
