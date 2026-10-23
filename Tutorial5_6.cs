    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace CS_practical
    {
       class Class_Tutorial5_6
        {
            public static void Tutorial5_6Main()
            {
                int[] arr = new int[5];
                Console.WriteLine("Enter 5 numbers");
                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine("Enter Element:");
                    arr[i] = int.Parse(Console.ReadLine());
                }

                int max = arr[0];
                int min = arr[0];

                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] > max)
                    {
                        max = arr[i];
                    }
                    if (arr[i] < min)
                    {
                        min = arr[i];
                    }
                }
                Console.WriteLine("Maximum number is: " + max);
                Console.WriteLine("Minimum number is: " + min);

                Console.ReadLine();

                Console.WriteLine("Name:- khush dobariya , Enrollment:- 25SOECE13052");
            }
        }
    }
