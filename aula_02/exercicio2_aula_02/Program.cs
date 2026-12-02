using System;
using System.Runtime.CompilerServices;

namespace Exercicio2
{
    public class Programa{
        static void Main(string []args)
        {
            int A = 10;
            int B = 6;
            int C = 9;
            int D = 8;

            int conta1 =  A - B;
            int conta2 = conta1 *C*D;

            Console.WriteLine(" Resultado:" + conta2);
        }
    }
}