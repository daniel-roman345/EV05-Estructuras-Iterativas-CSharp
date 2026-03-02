using System;

class Program
{
    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("===== MENU PRINCIPAL =====");
            Console.WriteLine("1. Tabla de multiplicar");
            Console.WriteLine("2. Suma de los primeros N números");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                opcion = 0;
            }

            switch (opcion)
            {
                case 1:
                    MostrarTabla();
                    break;

                case 2:
                    SumarNumeros();
                    break;

                case 3:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            Console.WriteLine();

        } while (opcion != 3);
    }

    static void MostrarTabla()
    {
        Console.Write("Ingrese un número: ");
        if (int.TryParse(Console.ReadLine(), out int numero))
        {
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{numero} x {i} = {numero * i}");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida.");
        }
    }

    static void SumarNumeros()
    {
        Console.Write("Ingrese un número N: ");
        if (int.TryParse(Console.ReadLine(), out int n))
        {
            int suma = 0;
            int contador = 1;

            while (contador <= n)
            {
                suma += contador;
                contador++;
            }

            Console.WriteLine($"La suma es: {suma}");
        }
        else
        {
            Console.WriteLine("Entrada inválida.");
        }
    }
}