using System;
using Desafio.Data;
using Desafio.Models;

namespace Desafio.Services
{
    // Completa cada metodo siguiendo el mismo patron usado en
    // Ejercicio_Clase/Services/EfCoreService.cs, pero con Curso y AcademiaContext.
    public class CursoService
    {
        public void AgregarCurso(string nombre, string profesor, int creditos)
        {
            // TODO 1: Abre un bloque "using" creando un AcademiaContext.
            // TODO 2: Crea un nuevo objeto Curso con los datos recibidos.
            // TODO 3: Agregalo al DbSet: contexto.Cursos.Add(...).
            // TODO 4: Llama a contexto.SaveChanges().
            // TODO 5: Escribe en consola un mensaje confirmando el registro.
        }

        public void ListarCursos()
        {
            // TODO 1: Abre un bloque "using" creando un AcademiaContext.
            // TODO 2: Recorre contexto.Cursos con un foreach.
            // TODO 3: Por cada curso, imprime Nombre, Profesor y CreditosAcademicos.
        }

        // --- Reto opcional (para quien termine antes) ---
        public void ListarCursosActivos()
        {
            // TODO 1: Abre un bloque "using" creando un AcademiaContext.
            // TODO 2: Usa LINQ (Where) para filtrar solo los cursos con Activo == true.
            // TODO 3: Imprime el resultado igual que en ListarCursos().
        }
    }
}
