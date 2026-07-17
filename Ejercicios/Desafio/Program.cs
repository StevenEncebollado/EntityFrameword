using System;
using Desafio.Data;
using Desafio.Services;

namespace Desafio
{
    class Program
    {
        static void Main()
        {
            using (var contexto = new AcademiaContext())
            {
                contexto.Database.EnsureDeleted();
                contexto.Database.EnsureCreated();
            }

            Console.WriteLine("=== MINI DESAFIO 9.2: CATALOGO DE CURSOS ACADEMICOS ===\n");

            try
            {
                var servicio = new CursoService();

                servicio.AgregarCurso("Bases de Datos II", "Ing. Jose Naranjo", 4);
                servicio.AgregarCurso("Programacion Web", "Ing. Maria Alava", 3);

                Console.WriteLine("\nCursos registrados:");
                servicio.ListarCursos();

                Console.WriteLine("\n(Reto opcional) Cursos activos:");
                servicio.ListarCursosActivos();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrio un error al conectar con la base de datos: {ex.Message}");
            }
        }
    }
}
