using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
    class Class_Tutorial6_6
    {
        public static void Tutorial6_6Main()
        {
            try
            {
                Console.Write("Enter First number:");
                int a = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter Second number:");
                int b = Convert.ToInt32(Console.ReadLine());

                int result = a / b;
                Console.WriteLine("Result: " + result);
            }
            catch (DivideByZeroException ex)
            { 
                Console.WriteLine("Error: "  + ex.Message);
            }
            Console.WriteLine("\nName:- khush dobariya , Enrollment:- 25SOECE13052");
        }
    }
}
