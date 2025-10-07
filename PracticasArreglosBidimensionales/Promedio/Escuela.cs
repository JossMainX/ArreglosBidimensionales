using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticasArreglosBidimensionales.Promedio
{
    internal class Escuela
    {
        private Estudiante[] estudiantes;
        private const int cantidadEstudiantes = 4;
        private const int cantidadAsignaturas = 3;

        public Escuela()
        {
            estudiantes = new Estudiante[cantidadEstudiantes];
        }

        public void RegistrarEstudiantes()
        {
            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                Console.Write($"Ingrese el nombre del estudiante {i + 1}: ");
                string nombre = Console.ReadLine();
                estudiantes[i] = new Estudiante(nombre, cantidadAsignaturas);

                for (int j = 0; j < cantidadAsignaturas; j++)
                {
                    Console.Write($"  Ingrese la nota {j + 1}: ");
                    estudiantes[i].Calificaciones[j] = double.Parse(Console.ReadLine());
                }
            }
        }

        public void MostrarResultados()
        {
            Console.WriteLine("\n--- PROMEDIO DE ESTUDIANTES ---");
            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                double promedio = estudiantes[i].CalcularPromedio();
                Console.WriteLine($"{estudiantes[i].Nombre}: {promedio:F2}");
            }

            Console.WriteLine("\n--- PROMEDIO POR ASIGNATURA ---");
            double[] promedioAsignatura = CalcularPromedioPorAsignatura();
            for (int j = 0; j < cantidadAsignaturas; j++)
            {
                Console.WriteLine($"Asignatura {j + 1}: {promedioAsignatura[j]:F2}");
            }
        }

        private double[] CalcularPromedioPorAsignatura()
        {
            double[] promedio = new double[cantidadAsignaturas];

            for (int j = 0; j < cantidadAsignaturas; j++)
            {
                double suma = 0;
                for (int i = 0; i < cantidadEstudiantes; i++)
                    suma += estudiantes[i].Calificaciones[j];

                promedio[j] = suma / cantidadEstudiantes;
            }

            return promedio;
        }
    }
}
