using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
    class Class_Tutorial5_2
    {
        public static void Tutorial5_2Main()
        {
            int[] arr = new int[5];
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Enter the value for element " + "{0}", i);
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            Array.Sort(arr);
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine("Value of element " + "{0} is {1}", i, arr[i]);
            }
            Console.WriteLine("Name:- khush dobariya , Enrollment:- 25SOECE13052");
        }
    }
}
