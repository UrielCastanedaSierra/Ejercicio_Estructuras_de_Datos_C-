@echo off
REM Script para crear estructura MVC y archivos base
REM Proyecto: SistemaCalificacionesMNV2
REM Autor: Tu Nombre
REM Fecha: 2024-06-15       
REM Descripción: Crea carpetas Models, Views, Controllers y archivos base.  
REM Uso: Ejecutar este script en el directorio raíz del proyecto.
REM Nota: Asegúrate de tener permisos para crear carpetas y archivos.
REM ==================================================
REM forma de uso del script en power shell:
REM cd "ruta\al\directorio\del\proyecto"
REM cmd /c crearEstructuraMVC.bat

REM ==================================================
REM uso del script en cmd:
REM cd "ruta\al\directorio\del\proyecto"        
REM CrearEstructuraMVC.bat
REM ==================================================  

REM Crear carpetas
echo Creando carpetas MVC...
mkdir Models
mkdir Views
mkdir Controllers

echo Creando archivos base...

REM === MODELS ===
echo using System; > Models\Alumno.cs
echo namespace SistemaCalificacionesMNV2.Models { >> Models\Alumno.cs
echo     public class Alumno { >> Models\Alumno.cs
echo         public int Id { get; set; } >> Models\Alumno.cs
echo         public string Nombre { get; set; } >> Models\Alumno.cs
echo         public double NotaFinal { get; set; } >> Models\Alumno.cs
echo     } >> Models\Alumno.cs
echo } >> Models\Alumno.cs

REM === VIEWS ===
echo using System; > Views\MenuView.cs
echo namespace SistemaCalificacionesMNV2.Views { >> Views\MenuView.cs
echo     public class MenuView { >> Views\MenuView.cs
echo         public static void MostrarMenu() { >> Views\MenuView.cs
echo             Console.WriteLine("=== Menú Principal ==="); >> Views\MenuView.cs
echo             Console.WriteLine("1. Registrar alumno"); >> Views\MenuView.cs
echo             Console.WriteLine("2. Mostrar alumnos"); >> Views\MenuView.cs
echo             Console.WriteLine("3. Salir"); >> Views\MenuView.cs
echo         } >> Views\MenuView.cs
echo     } >> Views\MenuView.cs
echo } >> Views\MenuView.cs

REM === CONTROLLERS ===
echo using System.Collections.Generic; > Controllers\AlumnoController.cs
echo using SistemaCalificacionesMNV2.Models; >> Controllers\AlumnoController.cs
echo namespace SistemaCalificacionesMNV2.Controllers { >> Controllers\AlumnoController.cs
echo     public class AlumnoController { >> Controllers\AlumnoController.cs
echo         private List^<Alumno^> alumnos = new List^<Alumno^>(); >> Controllers\AlumnoController.cs
echo         public void AgregarAlumno(Alumno alumno) { >> Controllers\AlumnoController.cs
echo             alumnos.Add(alumno); >> Controllers\AlumnoController.cs
echo         } >> Controllers\AlumnoController.cs
echo         public List^<Alumno^> ObtenerAlumnos() { >> Controllers\AlumnoController.cs
echo             return alumnos; >> Controllers\AlumnoController.cs
echo         } >> Controllers\AlumnoController.cs
echo     } >> Controllers\AlumnoController.cs
echo } >> Controllers\AlumnoController.cs

REM === PROGRAM ===
echo using SistemaCalificacionesMNV2.Views; > Program.cs
echo class Program { >> Program.cs
echo     static void Main(string[] args) { >> Program.cs
echo         MenuView menu = new MenuView(); >> Program.cs
echo         menu.MostrarMenu(); >> Program.cs
echo     } >> Program.cs
echo } >> Program.cs

echo Estructura MVC creada con archivos base.
pause
