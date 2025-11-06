using System;

namespace EserciziArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Inserisci la grandezza del vettore: ");
            int n = Convert.ToInt32((Console.ReadLine()));

            int[] numeri = new int[n];

            int s = 0, min = 1000, max = -1000;

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Inserisci l'elemento " + i);
                numeri[i] = Convert.ToInt32((Console.ReadLine()));

                s = s + numeri[i];

                if (numeri[i] < min)
                {

                    min = numeri[i];

                }

                if (numeri[i] > max)
                {

                    max = numeri[i];

                }

            }

            Console.WriteLine("Esercizio 1");

            for (int i = n - 1; i >= 0; i--)
            {
                Console.Write(numeri[i] + " ");
            }
            Console.WriteLine();

            Console.WriteLine("Esercizio 2");

            for (int i = 0; i < n; i++)
            {
                if (i % 2 != 0)
                {
                    Console.Write(numeri[i] + " ");
                }
            }
            Console.WriteLine();

            Console.WriteLine("Esercizio 3");

            for (int i = 0; i < n; i++)
            {
                if (numeri[i] % 2 != 0)
                {
                    Console.Write(numeri[i] + " ");
                }
            }
            Console.WriteLine();

            Console.WriteLine("Esercizio 4");

            int d = 0, p = 0;

            for (int i = 0; i < n; i++)
            {

                if (numeri[i] % 2 == 0)
                {

                    p = p + 1;

                }
                else
                {

                    d = d + 1;

                }

            }

            Console.WriteLine("i numeri pari sono: " + p);

            Console.WriteLine("i numeri dispari sono: " + d);


            Console.WriteLine("Esercizio 5");

            int m = 0;

            m = s / n;

            Console.WriteLine("la media e: " + m);

            Console.WriteLine("Il minimo tra i numeri e: " + min);

            Console.WriteLine("Il massimo tra i numeri e: " + max);

            Console.WriteLine("Esercizio 6");

            int[] v1 = { 7, 8, 5, 9, 4, 2 };
            int cMin = 0, cMax = 0; // conto i valori per determinar ela lunghezza dei due vettori

            Console.WriteLine("Dammi un valore per x");
            int x = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < v1.Length; i++) {

                if ( v1[i] < x )  {

                    cMin = cMin + 1;

                }
                else  {

                    cMax = cMax + 1;

                }

            }


            int[] v2 = new int [cMin];
            int[] v3 = new int [cMax];
            //creo i vettori

            int iMax = 0, iMin = 0;

            for (int i = 0; i < v1.Length; i++) {

                if (v1[i] < x)
                {

                    v2[iMin] = v1[i];
                    iMin = iMin + 1;

                }
                else
                {

                    v3[iMax] = v1[i];
                    iMax = iMax + 1;

                }

            }

            for (int i = 0; i < v2.Length; i++) {

                Console.WriteLine($"{v2[i]}");

            }

            Console.WriteLine();

            for (int i = 0; i < v3.Length; i++) {

                Console.WriteLine($"{v3[i]}");

            }

            //Vettore unione

            int[] v4 = {8 , 5, 7, 9, 1};
            int[] v5 = {1, 5,  7, 3, 6};
            int[] vU;



        }
    }
}