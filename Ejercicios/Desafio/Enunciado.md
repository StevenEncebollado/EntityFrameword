## Mini Desafío 9.2: Catálogo de Cursos Académicos

### Contexto
Este desafío es una variación del ejercicio guiado en clase (`Ejercicio_Clase`), pero con un dominio distinto: en lugar de un catálogo de libros, construirás un catálogo de cursos académicos. La estructura es idéntica a propósito: un Modelo (`Curso`), un DbSet (`Cursos`) y un DbContext (`AcademiaContext`) ya están listos; solo falta completar el Service.

### Objetivo
Practicar por tu cuenta el mismo flujo Modelo → DbSet → DbContext, esta vez sin la guía paso a paso, para consolidar el concepto.

### Instrucciones
1. Abre la carpeta `Desafio` en tu editor.
2. Dirígete al archivo `Services/CursoService.cs`.
3. Completa los métodos `AgregarCurso` y `ListarCursos` siguiendo los comentarios `TODO` (son el mismo patrón que usaste en el ejercicio guiado).
4. Ejecuta el programa con `dotnet run` y verifica que los cursos se guardan y se listan correctamente.

### Pistas
- El `Id` no se asigna manualmente: EF Core lo autogenera al guardar.
- `Database.EnsureCreated()` (ya incluido en `Program.cs`) crea la base de datos si no existe.
- Si el proyecto no compila por falta del proveedor de SQL Server, revisa que el paquete `Microsoft.EntityFrameworkCore.SqlServer` esté instalado (`dotnet restore`).

### Reto opcional (para quien termine antes)
Completa también `ListarCursosActivos()`, usando LINQ (`Where`) para mostrar únicamente los cursos con `Activo == true`.

### Tiempo estimado
15–20 minutos (25 minutos si se incluye el reto opcional).

> La carpeta `resolucion/` contiene la versión ya resuelta, por si quieres comparar tu resultado al terminar.
