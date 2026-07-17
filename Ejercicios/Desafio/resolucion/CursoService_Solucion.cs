using System;
using System.Linq;
using Desafio.Data;
using Desafio.Models;

namespace Desafio.Services
{
    // Version resuelta de CursoService. No se referencia desde Program.cs;
    // sirve solo como respaldo para comparar contra tu propia solucion.
    public class CursoServiceSolucion
    {
        public void AgregarCurso(string nombre, string profesor, int creditos)
        {
            using var contexto = new AcademiaContext();

            var nuevoCurso = new Curso
            {
                Nombre = nombre,
                Profesor = profesor,
                CreditosAcademicos = creditos
            };

            contexto.Cursos.Add(nuevoCurso);
            contexto.SaveChanges();

            Console.WriteLine($"[+] Curso '{nombre}' registrado correctamente.");
        }

        public void ListarCursos()
        {
            using var contexto = new AcademiaContext();

            foreach (var curso in contexto.Cursos)
            {
                Console.WriteLine($"- {curso.Nombre} | Profesor: {curso.Profesor} | Creditos: {curso.CreditosAcademicos}");
            }
        }

        public void ListarCursosActivos()
        {
            using var contexto = new AcademiaContext();

            var activos = contexto.Cursos.Where(c => c.Activo).ToList();

            foreach (var curso in activos)
            {
                Console.WriteLine($"- {curso.Nombre} | Profesor: {curso.Profesor} | Creditos: {curso.CreditosAcademicos}");
            }
        }
    }
}
