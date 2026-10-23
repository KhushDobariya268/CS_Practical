using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
   class Class_Tutorial5_8
    {
        public static void Tutorial5_8Main()
        {
            
            int[] arr = new int[5];
            Console.WriteLine("Enter 5 integers:");

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Enter Element:");
                arr[i] = int.Parse(Console.ReadLine());
            }

            Array.Sort(arr);
            Array.Reverse(arr);

           Console.WriteLine("Sorted array in descending order:");

            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }

            Console.WriteLine("\nName:- khush dobariya , Enrollment:- 25SOECE13052");
        }
    }
}
