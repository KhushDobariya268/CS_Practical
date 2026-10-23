using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
    class Class_Tutorial5_5
    {
        public static void Tutorial5_5Main()
        {
            int[] arr = {10, 20, 10, 30, 40, 10, 20, 30 };
            for(int i = 0; i < arr.Length; i++)
            {
                int count = 0;
                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == arr[j])
                    {
                        count++;
                    }
                }
                if (count > 1)
                {
                    Console.WriteLine(arr[i] + " occurs " + count + " times");
                }
            }
            Console.WriteLine("Name:- khush dobariya , Enrollment:- 25SOECE13052");
        }
    }
}
