using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
   class Class_Tutorial5_7
    {
        public static void Tutorial5_7Main()
        {
            int[] arr = new int[5];
            Console.WriteLine("Enter 5 integers:");

            int[] even = new int[5];
            int[] odd = new int[5];


            for(int i = 0; i < 5; i++)
            {
                Console.WriteLine("Enter Element:");
                arr[i] = int.Parse(Console.ReadLine());
            }

            for (int i = 0; i < 5; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    even[i] = arr[i];
                }
                else
                {
                    odd[i] = arr[i];
                }
            }

            Console.WriteLine("Even number: ");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(even[i]);
            }

            Console.WriteLine("Odd number: ");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(odd[i]);
            }

            Console.ReadLine();

            Console.WriteLine("Name:- khush dobariya , Enrollment:- 25SOECE13052");
        }
    }
}
