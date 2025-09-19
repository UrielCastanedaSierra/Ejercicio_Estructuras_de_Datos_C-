using SistemaMVC2.Controlador;

namespace SistemaMVC2.Vista
{
    public class VistaMenu
    {
        private ControladorPrincipal controlador = new();

        public void MostrarMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n\n--------------- MENÚ PRINCIPAL --------------");
                Console.WriteLine("1. Cargar datos desde Tablas Simuladas");
                Console.WriteLine("2. Cargar datos desde una Base de Datos MySQL");
                Console.WriteLine("---------------------------------------------");
                Console.WriteLine("3. Listar alumnos y sus asignaturas");
                Console.WriteLine("4. Ver notas de un alumno");
                Console.WriteLine("0. Salir");
                Console.WriteLine("---------------------------------------------");                
                Console.Write("Seleccione una Opción  --> ");
                var opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        controlador.CargarDatosSimulados();            
                        controlador.Pausa("\nPresiona una tecla para continuar...");                          
                        break;

                    case "2":
                        controlador.CargarDatosMySQL();       
                        controlador.Pausa("\nPresiona una tecla para continuar...");                                           
                        break;

                    case "3":
                        foreach (var alumno in controlador.ListaAlumnos)
                        {
                            Console.WriteLine($"\n👤 {alumno.Id} - {alumno.Nombres} {alumno.Apellidos}");
                            var notas = controlador.ObtenerNotasPorAlumno(alumno.Id);
                            if (notas.Count == 0)
                            {
                                Console.WriteLine("   ❌ Sin asignaturas registradas.");
                            }
                            else
                            {
                                foreach (var nota in notas)
                                {
                                    var asignatura = controlador.ListaAsignaturas.FirstOrDefault(a => a.CodAsignatura == nota.CodAsignatura);
                                    Console.WriteLine($"   📘 {asignatura?.NombreAsignatura} - Promedio: {nota.Promedio:F2}");
                                }
                            }
                        }
                        controlador.Pausa("\nPresiona una tecla para continuar...");
                        break;

                    case "4":
                        Console.Write("Ingrese ID del alumno: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            var alumno = controlador.ListaAlumnos.FirstOrDefault(a => a.Id == id);
                            if (alumno == null)
                            {
                                Console.WriteLine("❌ Alumno no encontrado.");
                            }
                            else
                            {
                                Console.WriteLine($"\n👤 {alumno.Nombres} {alumno.Apellidos}");
                                var notas = controlador.ObtenerNotasPorAlumno(id);
                                if (notas.Count == 0)
                                {
                                    Console.WriteLine("   ❌ Sin asignaturas registradas.");
                                }
                                else
                                {
                                    foreach (var nota in notas)
                                    {
                                        var asignatura = controlador.ListaAsignaturas.FirstOrDefault(a => a.CodAsignatura == nota.CodAsignatura);
                                        Console.WriteLine($"   📘 {asignatura?.NombreAsignatura} - Promedio: {nota.Promedio:F2}");
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("❌ ID inválido.");                            
                        }
                        controlador.Pausa("\nPresiona una tecla para continuar...");                        
                        break;

                    case "0":
                        Console.WriteLine("Saliendo del sistema...");
                        return;

                    default:
                        Console.WriteLine("❌ Opción inválida. Intente nuevamente.");
                        break;
                }
            }
        }
    }
}

