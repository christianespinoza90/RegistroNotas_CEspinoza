using System;

namespace RegistroNotas_CEspinoza
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RegistroNotas registro = new RegistroNotas();

            while (true)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("      SISTEMA DE REGISTRO DE NOTAS");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Matricular estudiante");
                Console.WriteLine("2. Registrar notas");
                Console.WriteLine("3. Imprimir notas");
                Console.WriteLine("4. Salir");
                Console.WriteLine("========================================");
                Console.Write("Seleccione una opción: ");

                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        registro.MatricularEstudiante();
                        break;

                    case "2":
                        registro.RegistrarNotas();
                        break;

                    case "3":
                        registro.ImprimirNotas();
                        break;

                    case "4":
                        Console.WriteLine("Gracias por utilizar el sistema.");
                        return;

                    case null:
                        return;

                    default:
                        Console.WriteLine("Opción incorrecta. Intente nuevamente.");
                        break;
                }
            }
        }
    }
}