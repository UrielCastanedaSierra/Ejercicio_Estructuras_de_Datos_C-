using SistemaMVC2.Modelo;

namespace SistemaMVC2.Controlador
{
    public class ControladorPrincipal
    {
        public List<Alumno> ListaAlumnos { get; private set; } = new();
        public List<Asignatura> ListaAsignaturas { get; private set; } = new();
        public List<NotasAlumno> ListaCalificaciones { get; private set; } = new();

        public void CargarDatosSimulados()
        {
            var repoSimulado = new RepositorioSimulado();
            ListaAlumnos = repoSimulado.LeerDatosSimuladosAlumnos();
            ListaAsignaturas = repoSimulado.LeerDatosSimuladosAsignaturas();
            ListaCalificaciones = repoSimulado.LeerDatosSimuladosNotas();
        }

        // -----------
        //  Método que realiza la conexión con la Base de datos  y trae la información de las tablas
        //  se instala  en el controlador
        // -----------------
        public void CargarDatosMySQL()
        {
            var repo = new RepositorioMySQL("server=localhost;user=root;password=;database=sistemacalificaciones1;");

            // ---- Abrimos la conexión con la Base de datos para luego leer las tablas y cargar datos
            if (repo.AbrirConexion() == false)
            {
                Console.WriteLine("❌ No se puede leer datos de Alumnos sin conexión a la base de datos.");
            }
            ListaAlumnos = repo.LeerDatosMySQL_Alumnos();
            ListaAsignaturas = repo.LeerDatosMySQL_Asignaturas();
            ListaCalificaciones = repo.LeerDatosMySQL_Notas();

            // ----  cerramos la conexión con la Base de datos
            repo.CerrarConexion();
        }

        public List<Alumno> ObtenerAlumnos()
        {
            return ListaAlumnos;
        }

        public List<NotasAlumno> ObtenerNotasPorAlumno(int id)
        {
            return ListaCalificaciones.Where(n => n.Id == id).ToList();
        }

        public void Pausa(string mensaje) {
            Console.WriteLine(mensaje);
            Console.ReadKey();
        }


    }
}
