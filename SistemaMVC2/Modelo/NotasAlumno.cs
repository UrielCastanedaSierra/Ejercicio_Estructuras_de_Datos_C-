namespace SistemaMVC2.Modelo
{
public class NotasAlumno
    {
        private int id;
        private string codAsignatura;
        private float[] notas;
        private float promedio;
        private int puesto;

        public int Id { get => id; set => id = value; }
        public string CodAsignatura { get => codAsignatura; set => codAsignatura = value; }
        public float[] Notas
        {
            get => notas;
            set
            {
                notas = value;
                CalcularPromedio();
            }
        }
        public float Promedio { get => promedio; }
        public int Puesto { get => puesto; set => puesto = value; }

        public NotasAlumno(int id, string codAsignatura, float[] notas)
        {
            this.id = id;
            this.codAsignatura = codAsignatura;
            this.notas = notas;
            CalcularPromedio();
        }

        private void CalcularPromedio()
        {
            promedio = notas.Length > 0 ? notas.Average() : 0;
        }

        public void ModificarNota(int index, float nuevaNota)
        {
            if (index >= 0 && index < notas.Length)
            {
                notas[index] = nuevaNota;
                CalcularPromedio();
            }
        }
    }
}
