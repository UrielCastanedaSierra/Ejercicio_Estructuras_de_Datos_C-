
namespace SistemaMVC2.Modelo
{
    public class Alumno
    {
        private int id;
        private string tipoDocumento;
        private string nombres;
        private string apellidos;
        private string telefono;
        private string direccion;
        private int codigoCiudad;
        private DateTime fechaNacimiento;
        private int estatura;
        private char genero;
        private char egresado;
        private bool estado;

        public int Id { get => id; set => id = value; }
        public string TipoDocumento { get => tipoDocumento; set => tipoDocumento = value; }
        public string Nombres { get => nombres; set => nombres = value; }
        public string Apellidos { get => apellidos; set => apellidos = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public int CodigoCiudad { get => codigoCiudad; set => codigoCiudad = value; }
        public DateTime FechaNacimiento { get => fechaNacimiento; set => fechaNacimiento = value; }
        public int Estatura { get => estatura; set => estatura = value; }
        public char Genero { get => genero; set => genero = value; }
        public char Egresado { get => egresado; set => egresado = value; }
        public bool Estado { get => estado; set => estado = value; }
    }
}
