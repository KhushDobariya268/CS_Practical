using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
    class Class_Tutorial5_4
    {
        public static void Tutorial5_4Main()
        {
            int[] arr1 = {10,20,25,30,35};
            int[] arr2 = new int[arr1.Length];
            for (int i = 0; i < arr1.Length; i++)
            {
                arr2 = arr1;
            }
            for (int i = 0; i < arr2.Length; i++)
            {
                Console.WriteLine("Copies Element");
                Console.WriteLine(arr2[i] + "");
            }
            Console.WriteLine("Name:- khush dobariya , Enrollment:- 25SOECE13052");
        }
    }
}
