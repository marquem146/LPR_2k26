using System;
using System.Runtime.CompilerServices;

namespace Exercicio1
{
    public class Programa{
        static void Main(string []args)
        {
            double raio = 2.00;
            const double pi = 3.1415;
            double calc_area = pi*raio*raio;

            Console.WriteLine("Area:" + calc_area.ToString("F4"));
        }
    }
}