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
                Console.WriteLine("1. Crear registro");
                Console.WriteLine("2. Leer registros");
                Console.WriteLine("3. Actualizar registro");
                Console.WriteLine("4. Eliminar registro");
                Console.WriteLine("5. Buscar registro (Nuevo)");
                Console.WriteLine("6. Salir");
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
                        Console.WriteLine("\n--- ACTUALIZAR REGISTRO ---");
                        if (registros.Count == 0)
                        {
                            Console.WriteLine("No hay registros para actualizar.");
                        }
                        else
                        {
                            Console.Write("Ingresa el número de la tarea a actualizar: ");
                            string entrada = Console.ReadLine();
                            if (int.TryParse(entrada, out int indice) && indice > 0 && indice <= registros.Count)
                            {
                                Console.Write("Escribe el nuevo texto: ");
                                registros[indice - 1] = Console.ReadLine();
                                Console.WriteLine("¡Registro actualizado exitosamente!");
                            }
                            else
                            {
                                Console.WriteLine("Número inválido.");
                            }
                        }
                        break;
                    case "4":
                        Console.WriteLine("\n--- ELIMINAR REGISTRO ---");
                        if (registros.Count == 0)
                        {
                            Console.WriteLine("No hay registros para eliminar.");
                        }
                        else
                        {
                            Console.Write("Ingresa el número de la tarea a eliminar: ");
                            string entradaEliminar = Console.ReadLine();
                            if (int.TryParse(entradaEliminar, out int indiceEliminar) && indiceEliminar > 0 && indiceEliminar <= registros.Count)
                            {
                                registros.RemoveAt(indiceEliminar - 1);
                                Console.WriteLine("¡Registro eliminado exitosamente!");
                            }
                            else
                            {
                                Console.WriteLine("Número inválido.");
                            }
                        }
                        break;
                    case "5":
                        Console.WriteLine("\n--- BUSCAR REGISTRO ---");
                        Console.Write("Ingresa la palabra a buscar: ");
                        string palabra = Console.ReadLine().ToLower();
                        bool encontrado = false;
                        for (int i = 0; i < registros.Count; i++)
                        {
                            if (registros[i].ToLower().Contains(palabra))
                            {
                                Console.WriteLine($"{i + 1}. {registros[i]}");
                                encontrado = true;
                            }
                        }
                        if (!encontrado) Console.WriteLine("No se encontraron coincidencias.");
                        break;
                    case "6":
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