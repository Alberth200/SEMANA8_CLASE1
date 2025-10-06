using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S8_EJ1_CLASE1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random num = new Random();
            int a = num.Next(5, 21);
            Console.WriteLine("a=" + a);
            int b = num.Next(5, 21);
            Console.WriteLine("b=" + b);
            int opcion;
            do
            {
                Console.Write("[1]Menor [2]Ordenar [3]Salir->");
                opcion = int.Parse(Console.ReadLine());
                Menu(opcion, a, b);
            } while (opcion != 3);
        }
        static void Menu(int opcion, int a, int b)
        {
            switch (opcion)
            {
                case 1: int rpta = CalcularMenor(a, b); Console.WriteLine("Menor=" + rpta);
                    break;
                case 2: Ordenar(ref a, ref b); Console.WriteLine("a=" + a + " b=" + b);
                    break;
                case 3: Console.WriteLine("Saliendo..");
                    break;
                default: Console.WriteLine("Opcion no valida");
                    break;
            }
        }
        static int CalcularMenor(int a, int b)
        {
            if (a < b) return a;
            else return b;
        }
        static void Ordenar(ref int a, ref int b)
        {
            if (a>b)
            { int aux = a; a = b; b = aux; }
        }
    }
}
