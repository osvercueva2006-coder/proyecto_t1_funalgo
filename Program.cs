using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_T1_COD
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de estudiantes a evaluar: ");
            int cantidad = int.Parse(Console.ReadLine());

            // Contadores para el resumen final
            int nuevos = 0;
            int renovacion = 0;
            int vencidos = 0;

            for (int i = 1; i <= cantidad; i++)
            {
                Console.Write($"Ingrese el año de ingreso del estudiante {i}: ");
                int anioIngreso = int.Parse(Console.ReadLine());

                if (anioIngreso == 2025)
                {
                    Console.WriteLine("Carnet nuevo");
                    nuevos++;
                }
                else if (anioIngreso >= 2023 && anioIngreso <= 2024)
                {
                    Console.WriteLine("Carnet en renovación");
                    renovacion++;
                }
                else if (anioIngreso < 2023)
                {
                    Console.WriteLine("Carnet vencido, requiere trámite especial");
                    vencidos++;
                }
                else
                {
                    Console.WriteLine("Año de ingreso no válido");
                }
            }

            // Mostrar resumen final
            Console.WriteLine("\n--- Resumen de Carnets ---");
            Console.WriteLine("Carnets nuevos: " + nuevos);
            Console.WriteLine("Carnets en renovación: " + renovacion);
            Console.WriteLine("Carnets vencidos: " + vencidos);

        }
    }
}
