using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Array_index_of
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Array unidimensionales
            int[] numeros = new int[5] { 10, 20, 30, 40, 50 };
            Console.WriteLine("Array unidimensional de numeros:");
            foreach (var numero in numeros)
            {
                Console.WriteLine(numero);
            }
            Console.WriteLine(" ");
            Console.ReadKey();

            int[] numeros2 = { 5, 15, 25, 35, 45 };
            Console.WriteLine("Array unidimensional de numeros2:");
            foreach (var numero in numeros2)
            {
                Console.WriteLine(numero);
            }
            Console.WriteLine(" ");
            Console.ReadKey();

            //Array bidimensionales
            int[,] matriz = new int[2, 3] 
            
            { { 1, 2, 3 }, { 4, 5, 6 } };
            Console.WriteLine("Array bidimensional de matriz:");
            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.Write(matriz[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine(" ");
            Console.ReadKey();
            //Array tridimensionales
            int[,,] cubo = new int[2, 2, 2] 
            { 
                { { 1, 2 }, { 3, 4 } }, 
                { { 5, 6 }, { 7, 8 } } 
            };
            Console.WriteLine("Array tridimensional de cubo:"); 
            for (int i = 0; i < cubo.GetLength(0); i++)
            {
                for (int j = 0; j < cubo.GetLength(1); j++)
                {
                    for (int k = 0; k < cubo.GetLength(2); k++)
                    {
                        Console.Write(cubo[i, j, k] + " ");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }


            // Metodo Array.IndexOf

            string[] frutas = { "Manzana", "Banana", "Naranja", "Chinola", "Pitahaya", "Limon", "Mango", "Uvas"  };
            int index = Array.IndexOf(frutas, "Naranja");
            int index2 = Array.IndexOf(frutas, "Banana");
            Console.WriteLine("Array IndexOf:");
            Console.WriteLine("Index of Orange: " + index);
            Console.WriteLine("Index of Banana: " + index2);
            Console.ReadKey();

            //array index of retorna -1 si no encuentra el elemento
            int index3 = Array.IndexOf(frutas, "Mangos");
            Console.WriteLine("Index of Mango: " + index3);
            Console.ReadKey();

            //array index of con inicio y cantidad
            int index4 = Array.IndexOf(frutas, "Chinola", 2, 2);
            Console.WriteLine("Index of Grapes starting from index 2: " + index4);
            Console.WriteLine(" ");
            Console.ReadKey();

            //Array.Clear
            //Array.Clear(frutas, 2, 4);
            //Console.WriteLine("Array after Clear:");
            //foreach (var fruta in frutas)
            {
               // Console.WriteLine(fruta);
            }
           // Console.ReadKey();

            //Array.Copy
            string[] frutas2 = new string[8];
            Array.Copy(frutas, frutas2, frutas.Length);
            Console.WriteLine("Array after Copy:");
            foreach (var fruta in frutas2)
            {
                Console.WriteLine(fruta);
            }
            Console.WriteLine(" ");
            Console.ReadKey();

            //Array.Sort
            Array.Sort(frutas);
            Console.WriteLine("Array after Sort:");
            foreach (var fruta in frutas)
            {
                Console.WriteLine(fruta);
            }
            Console.WriteLine(" ");
            Console.ReadKey();

            //Array.Reverse
            Array.Reverse(frutas);
            Console.WriteLine("Array after Reverse:");
            foreach (var fruta in frutas)
            {
                Console.WriteLine(fruta);
            }
            Console.ReadKey();


        }
    }
}
