using System;
using System.Collections.Generic;

class HistorialNavegacion
{
    static Stack<string> historial = new Stack<string>();

    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n===== HISTORIAL DE NAVEGACIÓN =====");
            Console.WriteLine("1. Visitar página");
            Console.WriteLine("2. Regresar");
            Console.WriteLine("3. Mostrar historial");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            int opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    VisitarPagina();
                    break;

                case 2:
                    RegresarPagina();
                    break;

                case 3:
                    MostrarHistorial();
                    break;

                case 4:
                    salir = true;
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
    }

    static void VisitarPagina()
    {
        Console.Write("Ingrese la página: ");
        string pagina = Console.ReadLine();

        historial.Push(pagina);

        Console.WriteLine("Visitando: " + pagina);
    }

    static void RegresarPagina()
    {
        if (historial.Count > 1)
        {
            historial.Pop();

            Console.WriteLine("Página actual: " + historial.Peek());
        }
        else if (historial.Count == 1)
        {
            historial.Pop();
            Console.WriteLine("No hay más páginas en el historial.");
        }
        else
        {
            Console.WriteLine("El historial está vacío.");
        }
    }

    static void MostrarHistorial()
    {
        if (historial.Count == 0)
        {
            Console.WriteLine("Historial vacío.");
            return;
        }

        Console.WriteLine("\nHistorial:");

        foreach (string pagina in historial)
        {
            Console.WriteLine("- " + pagina);
        }
    }
}