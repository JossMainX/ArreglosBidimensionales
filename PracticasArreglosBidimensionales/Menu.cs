using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PracticasArreglosBidimensionales.Promedio;
using PracticasArreglosBidimensionales.Matriz;


namespace PracticasArreglosBidimensionales
{
    internal class Menu
    {
        public void MostrarMenuPrincipal()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("=======================================");
                Console.WriteLine("   PRÁCTICAS SOBRE ARREGLOS BIDIMENSIONALES");
                Console.WriteLine("=======================================");
                Console.WriteLine("1. Promedio de estudiantes");
                Console.WriteLine("2. Procesar matriz (valor máximo y mínimo)");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = -1;
                }

                switch (opcion)
                {
                    case 1:
                        EjecutarPromedioEstudiantes();
                        break;
                    case 2:
                        EjecutarMatriz();
                        break;
                    case 0:
                        Console.WriteLine("Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }

        private void EjecutarPromedioEstudiantes()
        {
            Console.Clear();
            Escuela escuela = new Escuela();
            escuela.RegistrarEstudiantes();
            escuela.MostrarResultados();
        }

        private void EjecutarMatriz()
        {
            Console.Clear();
            Console.Write("Ingrese el número de filas: ");
            int filas = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el número de columnas: ");
            int columnas = int.Parse(Console.ReadLine());

            MatrizEnteros matriz = new MatrizEnteros(filas, columnas);
            matriz.LlenarMatriz();
            matriz.MostrarMatriz();

            Resultado maximo = matriz.ObtenerValorMaximo();
            Resultado minimo = matriz.ObtenerValorMinimo();

            Console.WriteLine($"\nValor máximo: {maximo}");
            Console.WriteLine($"Valor mínimo: {minimo}");
        }
    }
}
