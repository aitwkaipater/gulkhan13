using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gulkhan13
{
    class Program
    {
        static void Main()
        {
            int result = Multiply(5, 3);
            Console.WriteLine(result);

            Multiply(0, 10); 
        }

        static int Multiply(int a, int b)
        {
            Debug.Assert(a != 0 && b != 0, "Одна из переменных равна нулю");
            return a * b;
        }
    }
}

