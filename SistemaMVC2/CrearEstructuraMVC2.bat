@echo off
REM Script para crear estructura MVC y archivos base
REM Proyecto: -- se toma desde la ruta actual del sistema --
REM Autor: URIEL CATAÑEDA SIERRA (Con ayuda de ChatGPT - Copilot)
REM Fecha: 2024-06-15       
REM Descripción: Crea carpetas Modelo, Viesta, Controlador y archivos base.  
REM Uso: Ejecutar este script en el directorio raíz del proyecto.
REM Nota: Asegúrate de tener permisos para crear carpetas y archivos.
REM ==================================================
REM forma de uso del script en power shell:
REM cd "ruta\al\directorio\del\proyecto"
REM cmd /c crearEstructuraMVC2.bat

REM ==================================================
REM uso del script en cmd:
REM cd "ruta\al\directorio\del\proyecto"       
REM CrearEstructuraMVC2.bat
REM ==================================================  

@echo off
REM Obtener nombre del proyecto desde la carpeta actual
for %%F in (.) do set "Proyecto=%%~nxF"

echo Nombre del proyecto detectado: %Proyecto%
echo ----------------------------------------

REM Crear carpetas
echo Creando carpetas MVC...
mkdir Modelo
mkdir Viesta
mkdir Controlador

echo Creando archivos base...
REM ----------------------------

REM === MODELO === Crear archivo base 
echo using System; > Modelo\Alumno.cs
echo namespace %Proyecto%.Modelo { >> Modelo\Alumno.cs
echo     public class Alumno { >> Modelo\Alumno.cs
echo         public int Id { get; set; } >> Modelo\Alumno.cs
echo         public string Nombre { get; set; } >> Modelo\Alumno.cs
echo         public double NotaFinal { get; set; } >> Modelo\Alumno.cs
echo     } >> Modelo\Alumno.cs
echo } >> Modelo\Alumno.cs

REM === VIEWS ===
echo using System; > Vista\VistaMenu.cs
echo namespace  %Proyecto%.Vista { >> Vista\VistaMenu.cs
echo     public class VistaMenu { >> Vista\VistaMenu.cs
echo         public static void MostrarMenu() { >> Vista\VistaMenu.cs
echo             Console.WriteLine("=== Menú Principal ==="); >> Vista\VistaMenu.cs
echo             Console.WriteLine("1. Registrar alumno"); >> Vista\VistaMenu.cs
echo             Console.WriteLine("2. Mostrar alumnos"); >> Vista\VistaMenu.cs
echo             Console.WriteLine("3. Salir"); >> Vista\VistaMenu.cs
echo         } >> Vista\VistaMenu.cs
echo     } >> Vista\VistaMenu.cs
echo } >> Vista\VistaMenu.cs

REM === CONTROLADORES ===
echo using System.Collections.Generic; > Controlador\ControladorPrincipal.cs
echo using %Proyecto%.Modelo; >> Controlador\ControladorPrincipal.cs
echo namespace %Proyecto%.Controlador { >> Controlador\ControladorPrincipal.cs
echo     public class AlumnoController { >> Controlador\ControladorPrincipal.cs
echo         private List^<Alumno^> alumnos = new List^<Alumno^>(); >> Controlador\ControladorPrincipal.cs
echo         public void AgregarAlumno(Alumno alumno) { >> Controlador\ControladorPrincipal.cs
echo             alumnos.Add(alumno); >> Controlador\ControladorPrincipal.cs
echo         } >> Controlador\ControladorPrincipal.cs
echo         public List^<Alumno^> ObtenerAlumnos() { >> Controlador\ControladorPrincipal.cs
echo             return alumnos; >> Controlador\ControladorPrincipal.cs
echo         } >> Controlador\ControladorPrincipal.cs
echo     } >> Controlador\ControladorPrincipal.cs
echo } >> Controlador\ControladorPrincipal.cs


REM === PROGRAM ===
echo using  %Proyecto%.Vista; > Program.cs
echo class Program { >> Program.cs
echo     static void Main(string[] args) { >> Program.cs
echo         VistaManu MenuPrincipal = new MenuView(); >> Program.cs
echo         MenuPrincipal.MostrarMenu(); >> Program.cs
echo     } >> Program.cs
echo } >> Program.cs

echo Estructura MVC creada con archivos base.
pause


