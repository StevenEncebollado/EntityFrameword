using System;
using EjercicioClase.Data;
using EjercicioClase.Models;

namespace EjercicioClase.Services
{
    // Este servicio concentra el uso del DbContext y del DbSet<Libro>.
    // Completa cada metodo siguiendo los comentarios TODO.
    // Guiate por la Guia.pdf (seccion "Ejercicio guiado en clase").
    public class EfCoreService
    {
        public void AgregarLibro(string titulo, string autor, int anioPublicacion)
        {
            // TODO 1: Abre un bloque "using" creando un BibliotecaContext.
            // TODO 2: Crea un nuevo objeto Libro con los datos recibidos (titulo, autor, anioPublicacion).
            // TODO 3: Agregalo al DbSet: contexto.Libros.Add(...).
            // TODO 4: Llama a contexto.SaveChanges() para confirmar el cambio.
            // TODO 5: Escribe en consola un mensaje confirmando que el libro fue guardado.
        }

        public void ListarLibros()
        {
            // TODO 1: Abre un bloque "using" creando un BibliotecaContext.
            // TODO 2: Recorre contexto.Libros con un foreach (es un DbSet, se puede iterar directo).
            // TODO 3: Por cada libro, imprime en consola su Titulo, Autor y AnioPublicacion.
        }
    }
}
