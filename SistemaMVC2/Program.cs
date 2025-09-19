using SistemaMVC2.Vista;

/*
    * Sistema de Calificaciones - MVC Básico
    * Autor: Tu Nombre
    * Fecha: 2024-10-01
    * Descripción: Aplicación de consola que simula un sistema de calificaciones utilizando el patrón MVC.

   * Notas: Este proyecto es un ejercicio de programación y no debe ser utilizado en un entorno de producción.  
   * Las calificaciones y datos son simulados para fines educativos.
   * Estructura del proyecto:
    * - Models: Contiene las clases que representan los datos (Alumno, Asignatura, NotasAlumno).
    * - Views: Contiene las clases responsables de la interacción con el usuario (MenuView).
    * - Controllers: Contiene las clases que manejan la lógica de negocio (AlumnoController
    * - Program.cs: Punto de entrada de la aplicación.

SistemaCalificacionesMVC2/
├── Models/
│   ├── Alumno.cs
│   ├── Asignatura.cs
│   └── NotasAlumno.cs
├── Controllers/
│   └── AlumnoController.cs
├── Views/
│   └── MenuView.cs
└── Program.cs

*/


class Program
{
    static void Main(string[] args)
    {
        VistaMenu menu = new VistaMenu();
        menu.MostrarMenu();
    }
} 
