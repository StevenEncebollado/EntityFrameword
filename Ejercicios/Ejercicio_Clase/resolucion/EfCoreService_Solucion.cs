using System;
using EjercicioClase.Data;
using EjercicioClase.Models;

namespace EjercicioClase.Services
{
    // Version resuelta de EfCoreService.
    // Uso: comparar contra tu propia implementacion en Services/EfCoreService.cs
    // una vez que hayas completado los TODO. No se referencia desde Program.cs.
    public class EfCoreServiceSolucion
    {
        public void AgregarLibro(string titulo, string autor, int anioPublicacion)
        {
            using var contexto = new BibliotecaContext();

            var nuevoLibro = new Libro
            {
                Titulo = titulo,
                Autor = autor,
                AnioPublicacion = anioPublicacion
            };

            contexto.Libros.Add(nuevoLibro);
            contexto.SaveChanges();

            Console.WriteLine($"[+] Libro '{titulo}' guardado correctamente.");
        }

        public void ListarLibros()
        {
            using var contexto = new BibliotecaContext();

            foreach (var libro in contexto.Libros)
            {
                Console.WriteLine($"- {libro.Titulo} ({libro.AnioPublicacion}) - {libro.Autor}");
            }
        }
    }
}
