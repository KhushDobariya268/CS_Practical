using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
    class Class_Tutorial5_9
    {
        public static void Tutorial5_9Main()
        {
            int[] arr = { 10, 20, 30, 40, 50 };

            Console.WriteLine("Enter Position of emelment to be delete:");

            int pos  = Convert.ToInt32(Console.ReadLine());

            for (int i = pos - 1; i < arr.Length - 1; i++)
            {
                arr[i] = arr[i + 1];
            }

            Console.WriteLine("Array after deletion: ");

            for (int i = 0; i < arr.Length - 1; i++)
            {
                Console.Write(arr[i] + " ");
            }

            Console.ReadLine();

            Console.WriteLine("\nName:- khush dobariya , Enrollment:- 25SOECE13052");
        }
    }
}
