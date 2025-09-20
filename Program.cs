// Desarrollar un programa que solicite la carga de 10 números e imprima la suma de los últimos 5 valores ingresados.

using System;


namespace diez_num_for
{
    class Program
    {
        static void Main(string[] args)
        {
            int num=0, suma=0;

            for (int i = 1; i <= 10; i++)
            {
                Console.Write($"Ingrese un numero {i}: ");
                num = int.Parse(Console.ReadLine());
                if (i > 4)
                {
                    suma = suma + num;
                }
                
            }
            Console.Write($"La suma de los ultimos 5 numeros es: {suma}");
            Console.ReadKey();
        }
    }
}