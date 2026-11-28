using System;
using System.Collections.Generic;

namespace Tarea3Crud
{
    class Program
    {
        static List<string> registros = new List<string>();

        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("\n--- SISTEMA CRUD - Brayner Melo ---");
                Console.WriteLine("1. Crear registro (Listo)");
                Console.WriteLine("2. Leer registros (Listo)");
                Console.WriteLine("3. Actualizar registro (Pendiente)");
                Console.WriteLine("4. Eliminar registro (Pendiente)");
                Console.WriteLine("5. Salir");
                Console.Write("Selecciona una opción: ");
                
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Escribe la nueva tarea a registrar: ");
                        string nuevaTarea = Console.ReadLine();
                        registros.Add(nuevaTarea);
                        Console.WriteLine("¡Registro creado exitosamente!");
                        break;
                    case "2":
                        Console.WriteLine("\n--- LISTA DE REGISTROS ---");
                        if (registros.Count == 0)
                        {
                            Console.WriteLine("No hay registros todavía.");
                        }
                        else
                        {
                            for (int i = 0; i < registros.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {registros[i]}");
                            }
                        }
                        break;
                    case "3":
                        Console.WriteLine("Función Actualizar irá aquí.");
                        break;
                    case "4":
                        Console.WriteLine("Función Eliminar irá aquí.");
                        break;
                    case "5":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }
    }
}