# Actividad: Integración de Aplicaciones con Bases de Datos (.NET - Entity Framework)

Este repositorio contiene los entregables individuales correspondientes a la asignatura **Desarrollo de Sistemas de Información**, para el grupo tecnológico de .NET.

**Tema asignado:** 9.2 — Introducción a Entity Framework (DbContext, DbSet, modelos)
**Estudiante:** Steven Mero Castro
**Institución:** Pontificia Universidad Católica del Ecuador, Sede Manabí
**Docente:** Ing. José Luis Naranjo

Este material cubre **únicamente** el subtema 9.2. 

---

## 📁 Estructura del repositorio

* 📂 **`/Documentacion`**
  * `Teoria_Completa.pdf`: documento teórico (definición y propósito, componentes principales, flujo de trabajo, ventajas/desventajas, casos de uso y mejores prácticas).
  * `Presentacion_Final.pdf`: diapositivas utilizadas en la exposición del subtema.
* 📂 **`/Ejercicios`**
  * `Guia.pdf`: guía de clase con instrucciones paso a paso para el ejercicio guiado y el mini desafío.
  * 📂 **`/Ejercicio_Clase`**: ejercicio práctico para desarrollar en clase.
    - `Ejercicio_Clase.csproj`, `Program.cs`: proyecto .NET funcional, ya orquestado.
    - `Models/Libro.cs`, `Data/BibliotecaContext.cs`, `Utils/DatabaseHelper.cs`: ya completos.
    - `Services/EfCoreService.cs`: contiene los métodos que los compañeros completan en vivo (marcados con `TODO`).
    - `Enunciado.md`: enunciado del ejercicio.
    - `resolucion/EfCoreService_Solucion.cs`: versión ya resuelta, para autoevaluación.
  * 📂 **`/Desafio`**: mini desafío individual, mismo patrón que el ejercicio guiado pero con un dominio distinto (catálogo de cursos académicos).
    - Misma organización de carpetas que `Ejercicio_Clase`.
    - `Services/CursoService.cs` es el archivo a completar.
    - `resolucion/CursoService_Solucion.cs`: versión ya resuelta.

---

## 🎯 Alcance del subtema 9.2

El código de este repositorio demuestra el flujo introductorio de Entity Framework Core:

**Modelo → DbSet → DbContext → Base de datos**

Deliberadamente **no** incluye actualización/eliminación de registros (CRUD completo) ni migraciones — esos temas corresponden a los subtemas 9.4 y 9.3 del equipo, respectivamente. Aquí solo se agregan y consultan registros, que es suficiente para explicar qué es un Modelo, qué es un DbSet y qué responsabilidades tiene un DbContext.

---

## 🛠️ Requisitos previos

1. **.NET SDK 8.0**.
2. **SQL Server LocalDB** (se instala junto con Visual Studio) o una instancia de SQL Server accesible.
3. Editor de código: Visual Studio 2022, VS Code (con C# Dev Kit) o Rider.

Ambos proyectos (`Ejercicio_Clase` y `Desafio`) ya tienen su archivo `.csproj` con la dependencia `Microsoft.EntityFrameworkCore.SqlServer` declarada.

**Nota:** `Program.cs` en ambos proyectos llama a `Database.EnsureCreated()` (y `EnsureDeleted()` antes, para partir siempre de una base limpia). Esto significa que la base de datos y las tablas se generan automáticamente al ejecutar el programa, sin necesidad de aplicar migraciones manuales.

---

## 🚀 Instrucciones de ejecución

### 1. Ejercicio guiado en clase

```bash
cd Ejercicios/Ejercicio_Clase
dotnet restore
dotnet run
```

Antes de ejecutar, completa los `TODO` de `Services/EfCoreService.cs` (ver `Ejercicios/Guia.pdf` o `Ejercicios/Ejercicio_Clase/Enunciado.md`).

### 2. Mini desafío

```bash
cd Ejercicios/Desafio
dotnet restore
dotnet run
```

Antes de ejecutar, completa los `TODO` de `Services/CursoService.cs` (ver `Ejercicios/Desafio/Enunciado.md`).

---

## 📚 Material de referencia

Para la explicación conceptual completa (qué es EF Core, sus tres componentes, ventajas/desventajas, casos de uso y mejores prácticas), revisa `Documentacion/Teoria_Completa.pdf`. La guía práctica (`Ejercicios/Guia.pdf`) se enfoca en la ejecución del ejercicio y el desafío, y remite a este documento para la teoría.
