using System;

namespace RegistroEstudiantes
{
    class Program
    {
        static void Main(string[] args)
        {
            // Configuración inicial
            int cantidad = SolicitarCantidad();
            string[] nombres = new string[cantidad];
            double[] notas = new double[cantidad];

            // Registro de datos
            RegistrarDatos(nombres, notas);

            int opcion;
            do
            {
                MostrarMenu();
                opcion = int.Parse(Console.ReadLine());
                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        MostrarEstudiantes(nombres, notas);
                        break;
                    case 2:
                        double promedio = CalcularPromedio(notas);
                        Console.WriteLine($"El promedio general del grupo es: {promedio:F2}");
                        break;
                    case 3:
                        MostrarNotaExtrema(nombres, notas, true); // true para Mayor
                        break;
                    case 4:
                        MostrarNotaExtrema(nombres, notas, false); // false para Menor
                        break;
                    case 5:
                        ContarAprobadosReprobados(notas);
                        break;
                    case 6:
                        BuscarEstudiante(nombres, notas);
                        break;
                    case 7:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 7)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }

            } while (opcion != 7);
        }

        // --- FUNCIONES ---

        static int SolicitarCantidad()
        {
            int n;
            do
            {
                Console.Write("Ingrese la cantidad de estudiantes (máximo 10): ");
                n = int.Parse(Console.ReadLine());
            } while (n < 1 || n > 10);
            return n;
        }

        static void RegistrarDatos(string[] nombres, double[] notas)
        {
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"\nRegistro del estudiante #{i + 1}:");
                Console.Write("Nombre: ");
                nombres[i] = Console.ReadLine();

                double nota;
                do
                {
                    Console.Write("Nota final (0-10): ");
                    nota = double.Parse(Console.ReadLine());
                } while (nota < 0 || nota > 10);
                notas[i] = nota;
            }
            Console.Clear();
        }

        static void MostrarMenu()
        {
            Console.WriteLine("=== SISTEMA DE REGISTRO DE NOTAS ===");
            Console.WriteLine("1. Mostrar todos los estudiantes");
            Console.WriteLine("2. Calcular promedio del grupo");
            Console.WriteLine("3. Mostrar estudiante con mayor nota");
            Console.WriteLine("4. Mostrar estudiante con menor nota");
            Console.WriteLine("5. Contar aprobados y reprobados");
            Console.WriteLine("6. Buscar estudiante por nombre");
            Console.WriteLine("7. Salir");
            Console.Write("Seleccione una opción: ");
        }

        static void MostrarEstudiantes(string[] nombres, double[] notas)
        {
            Console.WriteLine("Lista de Estudiantes:");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"- {nombres[i]}: {notas[i]}");
            }
        }

        static double CalcularPromedio(double[] notas)
        {
            double suma = 0;
            foreach (double nota in notas)
            {
                suma += nota;
            }
            return suma / notas.Length;
        }

        static void MostrarNotaExtrema(string[] nombres, double[] notas, bool buscarMayor)
        {
            double extrema = notas[0];
            int indice = 0;

            for (int i = 1; i < notas.Length; i++)
            {
                if (buscarMayor)
                {
                    if (notas[i] > extrema) { extrema = notas[i]; indice = i; }
                }
                else
                {
                    if (notas[i] < extrema) { extrema = notas[i]; indice = i; }
                }
            }

            string tipo = buscarMayor ? "mayor" : "menor";
            Console.WriteLine($"El estudiante con la {tipo} nota es {nombres[indice]} con {notas[indice]}");
        }

        static void ContarAprobadosReprobados(double[] notas)
        {
            int aprobados = 0, reprobados = 0;
            foreach (double nota in notas)
            {
                if (nota >= 6) aprobados++;
                else reprobados++;
            }
            Console.WriteLine($"Aprobados: {aprobados}");
            Console.WriteLine($"Reprobados: {reprobados}");
        }

        static void BuscarEstudiante(string[] nombres, double[] notas)
        {
            Console.Write("Ingrese el nombre a buscar: ");
            string busqueda = Console.ReadLine();
            bool encontrado = false;

            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == busqueda.ToLower())
                {
                    Console.WriteLine($"Estudiante encontrado: {nombres[i]} - Nota: {notas[i]}");
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado) Console.WriteLine("El estudiante no se encuentra en el registro.");
        }
    }
}