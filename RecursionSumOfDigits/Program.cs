using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecursionSumOfDigits
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число:");
            int n = int.Parse(Console.ReadLine());

            int result = SumDigits(n);
            Console.WriteLine(result);
        }

        static int SumDigits(int n)
        {
            if (n == 0) 
                return 0;
            int lastDigit = n % 10;
            int rest = n / 10;
            return (lastDigit + SumDigits(rest));
        }
    }
}
