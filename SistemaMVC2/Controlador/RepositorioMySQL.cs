 //-------------
// CODIGO PARA ENLAZAR CON UNA BASE DE DATOS MySQL  
//  y cargar los listados de ALUMNOS,  ASIGNATURAS y CALIFICACIONES
// ----------------
using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;
using SistemaMVC2.Modelo;

namespace SistemaMVC2.Controlador
{
    public class RepositorioMySQL

    {
        private readonly string connectionString;
        private MySqlConnection conexion;

        public RepositorioMySQL(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public List<Alumno> LeerDatosMySQL_Alumnos()
        {
            var ListaAlumnos = new List<Alumno>();

            try
            {
                string query = @"SELECT id, tipoDocumento, nombres, apellidos, telefono, direccion, 
                                            codigoCiudad, fechaNacimiento, estatura, genero, egresado, estado 
                                    FROM Alumno";

                using var cmd = new MySqlCommand(query, conexion);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var alumno = new Alumno
                    {
                        Id = reader.GetInt32("id"),
                        TipoDocumento = reader.GetString("tipoDocumento"),
                        Nombres = reader.GetString("nombres"),
                        Apellidos = reader.GetString("apellidos"),
                        Telefono = reader.GetString("telefono"),
                        Direccion = reader.GetString("direccion"),
                        CodigoCiudad = reader.GetInt32("codigoCiudad"),
                        FechaNacimiento = reader.GetDateTime("fechaNacimiento"),
                        Estatura = reader.GetInt32("estatura"),
                        Genero = reader.GetChar("genero"),
                        Egresado = reader.GetChar("egresado"),
                        Estado = reader.GetBoolean("estado")
                    };
                    ListaAlumnos.Add(alumno);
                }
                Console.WriteLine($"📅✅  Se cargaron datos correctamente {ListaAlumnos.Count} alumnos.");
                return ListaAlumnos;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al leer alumnos: {ex.Message}");
                return ListaAlumnos; // Retorna lista en su estado actual                 
            }             
        }

        public List<Asignatura> LeerDatosMySQL_Asignaturas()
        {
            List<Asignatura> ListaAsignaturas = new List<Asignatura>();

            try
            {
                string query = @"SELECT codAsignatura, nombreAsignatura FROM Asignatura";

                using var cmd = new MySqlCommand(query, conexion);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    var asignatura = new Asignatura
                    {
                        CodAsignatura = reader.GetString("codAsignatura"),
                        NombreAsignatura = reader.GetString("nombreAsignatura")
                    };
                    ListaAsignaturas.Add(asignatura);
                }
                Console.WriteLine($"📅✅  Se cargaron datos correctamente {ListaAsignaturas.Count} asignaturas.");
                return ListaAsignaturas;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al leer Asignaturas: {ex.Message}");
                return ListaAsignaturas; // Retorna lista en su estado actual

            }             
        }

        public List<NotasAlumno> LeerDatosMySQL_Notas()
        {
            List<NotasAlumno> ListaCalificaciones = new List<NotasAlumno>();

            try
            {
                string query = @"SELECT id, codAsignatura, nota1, nota2, nota3, nota4 
                                FROM NotasAlumno";

                using var cmd = new MySqlCommand(query, conexion);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    float[] notas = new float[4];
                    notas[0] = reader.GetFloat("nota1");
                    notas[1] = reader.GetFloat("nota2");
                    notas[2] = reader.GetFloat("nota3");
                    notas[3] = reader.GetFloat("nota4");

                    var notaAlumno = new NotasAlumno(
                        reader.GetInt32("id"),
                        reader.GetString("codAsignatura"),
                        notas
                    );

                    ListaCalificaciones.Add(notaAlumno);
                }
                Console.WriteLine($"📅✅  Se cargaron datos correctamente {ListaCalificaciones.Count} Registros de calificaciones.");
                return ListaCalificaciones;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al leer Calificaciones: {ex.Message}");
                return ListaCalificaciones; // Retorna listado de calificaciones en su estado actual
            }             
        }

        public bool AbrirConexion(string connectionString = "")
        {
            if (connectionString == "") connectionString = this.connectionString;

            try
            {
                conexion = new MySqlConnection(connectionString);
                conexion.Open();

                // Si llega aquí, la conexión fue exitosa
                Console.WriteLine("🔌✅  Conexión con la B.D. establecida correctamente.");
                return true;
            }
            catch (MySqlException ex)
            {
                // Error relacionado con MySQL
                Console.WriteLine($"❌ Error de conexión MySQL: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                // Otro tipo de error inesperado
                Console.WriteLine($"⚠️ Error general: {ex.Message}");
                return false;
            }
        }

        // Cerramos la conexión para liberar recursos de memoria y procesamiento
        public void CerrarConexion()
        {
            if (conexion != null && conexion.State == System.Data.ConnectionState.Open)
                conexion.Close();
            Console.WriteLine("🔌 Conexión con la B.D. cerrada.");
            conexion.Dispose();
        }

    }
}