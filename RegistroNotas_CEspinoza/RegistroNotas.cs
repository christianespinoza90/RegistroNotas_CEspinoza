using System;
using System.Collections.Generic;

namespace RegistroNotas_CEspinoza
{
    public class RegistroNotas
    {
        private List<Estudiante> estudiantes = new List<Estudiante>();

        public void MatricularEstudiante()
        {
            Console.WriteLine("\n--- MATRICULAR ESTUDIANTE ---");

            Console.Write("Ingrese el nombre: ");
            string nombre = Console.ReadLine() ?? "";

            Console.Write("Ingrese el apellido: ");
            string apellido = Console.ReadLine() ?? "";

            Console.Write("Ingrese código del estudiante: ");
            string codigo = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(apellido) ||
                string.IsNullOrWhiteSpace(codigo))
            {
                Console.WriteLine("Debe completar todos los campos.");
                return;
            }

            if (estudiantes.Exists(e => e.Codigo == codigo))
            {
                Console.WriteLine("El código ya está registrado.");
                return;
            }

            Estudiante nuevo = new Estudiante
            {
                Nombre = nombre,
                Apellido = apellido,
                Codigo = codigo
            };

            estudiantes.Add(nuevo);

            Console.WriteLine("Estudiante matriculado correctamente.");
        }
        
        public void RegistrarNotas()
        {
            Console.WriteLine("\n--- REGISTRAR NOTAS ---");

            Console.Write("Ingrese el código del estudiante: ");
            string codigo = (Console.ReadLine() ?? "").Trim();

            Estudiante? estudiante = estudiantes.Find(
                e => e.Codigo == codigo);

            if (estudiante == null)
            {
                Console.WriteLine("No existe estudiante con ese código.");
                return;
            }

            Console.WriteLine($"Estudiante: {estudiante.Nombre} {estudiante.Apellido}");

            estudiante.Participacion = ValidarNota("participación en clase");
            estudiante.Deberes = ValidarNota("deberes");
            estudiante.Lecciones = ValidarNota("lecciones");
            estudiante.Examen = ValidarNota("examen");

            Console.WriteLine("Notas registradas correctamente.");
        }

        private double ValidarNota(string tipoNota)
        {
            double nota;

            while (true)
            {
                Console.Write($"Ingrese nota de {tipoNota}: ");

                if (double.TryParse(Console.ReadLine(), out nota)
                    && nota >= 0 && nota <= 10)
                {
                    return nota;
                }

                Console.WriteLine("Error: ingrese un número entre 0 y 10.");
            }
        }
        
        public void ImprimirNotas()
        {
            Console.WriteLine("\n--- REPORTE DE NOTAS ---");

            if (estudiantes.Count == 0)
            {
                Console.WriteLine("No existen estudiantes matriculados.");
                return;
            }

            foreach (Estudiante estudiante in estudiantes)
            {
                string nombreCompleto = estudiante.Nombre + " " +
                                        estudiante.Apellido;

                Console.WriteLine(
                    $"{nombreCompleto,-25}" +
                    $"PART: {estudiante.Participacion,-6}" +
                    $"DEB: {estudiante.Deberes,-6}" +
                    $"LEC: {estudiante.Lecciones,-6}" +
                    $"EXA: {estudiante.Examen,-6}" +
                    $"PROM: {estudiante.CalcularPromedio():F2}");
            }
        }


    }
}
