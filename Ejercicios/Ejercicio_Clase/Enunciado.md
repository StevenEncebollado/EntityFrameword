## Ejercicio 9.2: Introducción a Entity Framework (Modelos, DbSet y DbContext)

### Contexto
Entity Framework Core (EF Core) es el ORM oficial de .NET: permite trabajar con la base de datos usando clases y objetos de C#, en lugar de escribir SQL a mano. En este ejercicio se construye un catálogo mínimo de libros para observar cómo un **Modelo** (`Libro`), un **DbSet** (`Libros`) y un **DbContext** (`BibliotecaContext`) trabajan juntos.

Este ejercicio se queda deliberadamente en lo introductorio: solo agrega y lista registros. No cubre actualización ni eliminación (CRUD completo, tema 9.4) ni migraciones (tema 9.3).

### Objetivo
Completar el uso del `DbSet<Libro>` dentro de `Services/EfCoreService.cs`, apoyándote en el `BibliotecaContext` ya configurado, para guardar y listar libros.

### Instrucciones
1. Abre la carpeta `Ejercicio_Clase` en tu editor.
2. Dirígete al archivo `Services/EfCoreService.cs`.
3. Encontrarás dos métodos vacíos: `AgregarLibro` y `ListarLibros`.
4. Sigue los comentarios `TODO` de cada método y complétalos usando `BibliotecaContext` y el `DbSet<Libro> Libros`.
5. Ejecuta el programa con `dotnet run`.

### Resultado esperado
La consola debe mostrar la confirmación de cada libro agregado y, después, la lista completa de libros guardados con su título, autor y año de publicación.

> Si te quedas atascado, la guía (`Ejercicios/Guia.pdf`) explica cada TODO paso a paso, y la carpeta `resolucion/` contiene la versión ya resuelta para comparar tu resultado.
