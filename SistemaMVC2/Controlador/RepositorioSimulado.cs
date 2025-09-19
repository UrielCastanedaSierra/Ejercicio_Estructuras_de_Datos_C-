 //-------------
// CODIGO PARA CARGAR DATOS SIMULADOS DESDE Estructuras EN MEMORIA  
//  se cargan los listados de ALUMNOS,  ASIGNATURAS y CALIFICACIONES
// ----------------
using System;
using SistemaMVC2.Modelo;

namespace SistemaMVC2.Controlador
{
    public class RepositorioSimulado
    {
        // variables de estructuras en memoria
        Dictionary<string, string> dicAsignaturas;  // diccionario de asignaturas
        List<Alumno> datosAlumnos;           // lista de alumnos
        Dictionary<(int, string), float[]> calificacionesFijas; // diccionario de calificaciones fijas

        public RepositorioSimulado()    // Constructor
        {
            // Cargamos UNA ESTRUCTURA  tipo diccionario y definimos las asignaturas simuladas
            dicAsignaturas = new Dictionary<string, string>
            {
                { "MAT", "Matemáticas" },
                { "PROG1", "Programación1" },
                { "PROG2", "Programación2" },
                { "ESTDAT", "Estructuras de Datos" },
                { "REDES1", "Redes de comunicaciones" },
                { "BDATOS", "Bases de datos" }
            };

            // Cargamos datos desde una lista de alumnos simulados (estructura LISTADO)
            datosAlumnos = new List<Alumno>
            {
                new Alumno { Id = 101, TipoDocumento = "CC", Nombres = "Juanita", Apellidos = "Guerrero", Telefono = "3001111111", Direccion = "Calle 1", CodigoCiudad = 11001, FechaNacimiento = new DateTime(2005, 1, 1), Estatura = 165, Genero = 'F', Egresado = 'N', Estado = true },
                new Alumno { Id = 120, TipoDocumento = "TI", Nombres = "Matías", Apellidos = "Castañeda", Telefono = "3002222222", Direccion = "Calle 2", CodigoCiudad = 25075, FechaNacimiento = new DateTime(2006, 2, 2), Estatura = 180, Genero = 'M', Egresado = 'N', Estado = true },
                new Alumno { Id = 302, TipoDocumento = "CC", Nombres = "María Emma", Apellidos = "Sierra", Telefono = "3000101010", Direccion = "Calle 9", CodigoCiudad = 25075, FechaNacimiento = new DateTime(1935, 5, 4), Estatura = 150, Genero = 'F', Egresado = 'S', Estado = true },
                new Alumno { Id = 404, TipoDocumento = "CC", Nombres = "Sofía", Apellidos = "Martínez", Telefono = "3003333333", Direccion = "Calle 3", CodigoCiudad = 11001, FechaNacimiento = new DateTime(2005, 3, 3), Estatura = 160, Genero = 'F', Egresado = 'N', Estado = true },
                new Alumno { Id = 505, TipoDocumento = "PAS", Nombres = "Diego", Apellidos = "García", Telefono = "3004444444", Direccion = "Calle 4", CodigoCiudad = 25075, FechaNacimiento = new DateTime(2006, 4, 4), Estatura = 175, Genero = 'M', Egresado = 'N', Estado = true },
                new Alumno { Id = 606, TipoDocumento = "CC", Nombres = "Valentina", Apellidos = "López", Telefono = "3005555555", Direccion = "Calle 5", CodigoCiudad = 25075, FechaNacimiento = new DateTime(2006, 5, 5), Estatura = 170, Genero = 'F', Egresado = 'N', Estado = true },
                new Alumno { Id = 707, TipoDocumento = "PEP", Nombres = "Mateo", Apellidos = "Hernández", Telefono = "3006666666", Direccion = "Calle 6", CodigoCiudad = 25075, FechaNacimiento = new DateTime(2006, 6, 6), Estatura = 185, Genero = 'M', Egresado = 'N', Estado = true },
                new Alumno { Id = 808, TipoDocumento = "CC", Nombres = "Isabella", Apellidos = "Ramírez", Telefono = "3007777777", Direccion = "Calle 7", CodigoCiudad = 25075, FechaNacimiento = new DateTime(2006, 7, 7), Estatura = 160, Genero = 'F', Egresado = 'N', Estado = true },
                new Alumno { Id = 909, TipoDocumento = "CC", Nombres = "Emilio", Apellidos = "Salazar", Telefono = "3008888888", Direccion = "Calle 8", CodigoCiudad = 25075, FechaNacimiento = new DateTime(2006, 8, 8), Estatura = 170, Genero = 'M', Egresado = 'N', Estado = true },
                new Alumno { Id = 1001, TipoDocumento = "CC", Nombres = "Sebastián", Apellidos = "Pérez", Telefono = "3010000000", Direccion = "Calle 10", CodigoCiudad = 25231, FechaNacimiento = new DateTime(2014, 10, 10), Estatura = 169, Genero = 'M', Egresado = 'N', Estado = false }
            };

            // Cargamos la lista de calificaciones fijas simuladas  ESTRUCTURA tipo DICCIONARIO
            calificacionesFijas = new Dictionary<(int, string), float[]>
            {
                {(101, "MAT"),     new float[] {4.5f, 4.0f, 3.8f, 4.2f}},
                {(101, "PROG1"),   new float[] {3.5f, 3.7f, 3.9f, 4.0f}},
                {(101, "ESTDAT"),  new float[] {4.1f, 4.3f, 4.0f, 4.2f}},

                {(120, "PROG2"),   new float[] {2.5f, 2.8f, 3.0f, 2.9f}},
                {(120, "REDES1"),  new float[] {3.2f, 3.5f, 3.1f, 3.3f}},
                {(120, "BDATOS"),  new float[] {4.0f, 4.1f, 4.2f, 4.3f}},

                {(302, "MAT"),     new float[] {3.0f, 3.2f, 3.1f, 3.3f}},
                {(302, "PROG1"),   new float[] {4.5f, 4.6f, 4.7f, 4.8f}},
                {(302, "BDATOS"),  new float[] {2.0f, 2.1f, 2.2f, 2.3f}},

                {(404, "MAT"),     new float[] {3.5f, 3.6f, 3.7f, 3.8f}},
                {(404, "PROG2"),   new float[] {4.0f, 4.1f, 4.2f, 4.3f}},

                {(505, "REDES1"),  new float[] {2.5f, 2.6f, 2.7f, 2.8f}},
                {(505, "BDATOS"),  new float[] {3.0f, 3.1f, 3.2f, 3.3f}},

                {(606, "ESTDAT"),  new float[] {4.2f, 4.3f, 4.4f, 4.5f}},
                {(606, "PROG1"),   new float[] {3.8f, 3.9f, 4.0f, 4.1f}},

                {(707, "MAT"),     new float[] {2.0f, 2.1f, 2.2f, 2.3f}},
                {(808, "PROG2"),   new float[] {3.5f, 3.6f, 3.7f, 3.8f}},
                {(909, "BDATOS"),  new float[] {4.5f, 4.6f, 4.7f, 4.8f}}
                // 1001 no tiene asignaturas
            };
        }

        // --- Trasferimos los datos simulados de los Alumnos al listado manejado por el programa
        public List<Alumno> LeerDatosSimuladosAlumnos()
        {
            var ListaAlumnos = new List<Alumno>();
            ListaAlumnos.AddRange(datosAlumnos);
            Console.WriteLine($"✅ Se cargaron correctamente datos Simulados de {ListaAlumnos.Count} alumnos.");
            return ListaAlumnos;
        }

        // --- Trasferimos los datos simulados de las ASIGNATURAS al listado manejado por el programa
        public List<Asignatura> LeerDatosSimuladosAsignaturas()
        {
            var ListaAsignaturas = new List<Asignatura>();
            ListaAsignaturas.AddRange(dicAsignaturas.Select(kvp => new Asignatura
            {
                CodAsignatura = kvp.Key,
                NombreAsignatura = kvp.Value
            }));
            Console.WriteLine($"✅ Se cargaron correctamente datos Simulados de {ListaAsignaturas.Count} asignaturas.");
            return ListaAsignaturas;
        }

        // --- Trasferimos los datos simulados de LAS NOTAS al listado manejado por el programa
        public List<NotasAlumno> LeerDatosSimuladosNotas()
        {
            var ListaCalificaciones = new List<NotasAlumno>();
            foreach (var kvp in calificacionesFijas)
            {
                ListaCalificaciones.Add(new NotasAlumno(kvp.Key.Item1, kvp.Key.Item2, kvp.Value));
            }
            Console.WriteLine($"✅ Se cargaron correctamente datos Simulados de {ListaCalificaciones.Count} Calificaciones.");
            return ListaCalificaciones;
        }

    }
}