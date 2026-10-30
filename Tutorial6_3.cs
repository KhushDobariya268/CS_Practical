using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
    delegate int Calculate(int x, int y);
    class C
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }
        public static int Mul(int a, int b)
        {
            return a * b;
        }
        public static int Sub(int a, int b)
        {
            return a - b;
        }
        public static int Div(int a, int b)
        {
            return a / b;
        }
    }

    class Class_Tutorial6_3
    {
        public static void Tutorial6_3Main()
        {
            Console.WriteLine("Enter first number: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number: ");
            int b = Convert.ToInt32(Console.ReadLine());    

            Calculate c;

            c = C.Add;
            Console.WriteLine("Addition: " + c(a, b));

            c = C.Mul;
            Console.WriteLine("Multiplication: " + c(a, b));

            c = C.Sub;
            Console.WriteLine("Subtraction: " + c(a, b));

            c = C.Div;
            Console.WriteLine("Division: " + c(a, b));

            Console.WriteLine("\nName:- khush dobariya , Enrollment:- 25SOECE13052");
        }
    }
}
