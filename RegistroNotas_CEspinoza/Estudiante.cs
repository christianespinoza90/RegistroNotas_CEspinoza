namespace RegistroNotas_CEspinoza
{
    public class Estudiante
    {
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public string Codigo { get; set; } = "";

        public double Participacion { get; set; }
        public double Deberes { get; set; }
        public double Lecciones { get; set; }
        public double Examen { get; set; }

        public double CalcularPromedio()
        {
            return (Participacion + Deberes +
                    Lecciones + Examen) / 4;
        }
    }
}