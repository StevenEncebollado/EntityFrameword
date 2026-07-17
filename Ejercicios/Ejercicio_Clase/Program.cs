using System;
using EjercicioClase.Data;
using EjercicioClase.Services;

namespace EjercicioClase
{
    class Program
    {
        static void Main()
        {
            // Se parte de una base de datos limpia cada vez que se ejecuta el ejercicio,
            // para que el resultado en consola sea siempre el mismo.
            using (var contexto = new BibliotecaContext())
            {
                contexto.Database.EnsureDeleted();
                contexto.Database.EnsureCreated();
            }

            Console.WriteLine("=== EJERCICIO 9.2: INTRODUCCION A ENTITY FRAMEWORK ===");
            Console.WriteLine("=== (Modelos, DbSet y DbContext) ===\n");

            try
            {
                var servicio = new EfCoreService();

                servicio.AgregarLibro("Cien Anios de Soledad", "Gabriel Garcia Marquez", 1967);
                servicio.AgregarLibro("1984", "George Orwell", 1949);

                Console.WriteLine("\nLibros guardados en la base de datos:");
                servicio.ListarLibros();
            }
            catch (Exception ex)
            {
                // Manejo de excepciones: base de datos no disponible, cadena de
                // conexion invalida, LocalDB no instalado, etc.
                Console.WriteLine($"Ocurrio un error al conectar con la base de datos: {ex.Message}");
            }
        }
    }
}
