using System;

class Program
{
    static int inicio = 0;
    static int fin = -1;
    static int[] cola = new int[5];

    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("COLA ESTATICA");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Eliminar");
            Console.WriteLine("3. Mostrar");
            Console.WriteLine("4. Salir");
            Console.Write("Opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Insertar();
                    break;
                case 2:
                    Eliminar();
                    break;
                case 3:
                    Mostrar();
                    break;
            }

            Console.ReadKey();
        } while (opcion != 4);
    }

    static void Insertar()
    {
        if (fin == cola.Length - 1)
        {
            Console.WriteLine("La cola está llena");
        }
        else
        {
            fin++;
            Console.Write("Ingrese el valor: ");
            cola[fin] = int.Parse(Console.ReadLine());
            Console.WriteLine("Elemento insertado");
        }
    }

    static void Eliminar()
    {
        if (inicio > fin)
        {
            Console.WriteLine("La cola está vacía");
        }
        else
        {
            Console.WriteLine("Elemento eliminado: " + cola[inicio]);
            inicio++;
        }
    }

    static void Mostrar()
    {
        if (inicio > fin)
        {
            Console.WriteLine("La cola está vacía");
        }
        else
        {
            Console.WriteLine("Elementos de la cola:");
            for (int i = inicio; i <= fin; i++)
            {
                Console.WriteLine(cola[i]);
            }
        }
    }
}
