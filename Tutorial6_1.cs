using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
    interface IEmployee
    {
        void GetEmpDetails();
        void ShowEmpDetails();
    }

    class Employee3 : IEmployee
    {
         string empName;
        int empAge;
        string empDesignation;
        public void GetEmpDetails()
        {

            Console.WriteLine("Enter Employee Name: ");
            empName = Console.ReadLine();

            Console.WriteLine("Enter Employee Age: ");
            empAge = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Employee Designation: ");
            empDesignation = Console.ReadLine();
        }
        public void ShowEmpDetails()
        {
            Console.WriteLine("Employee Name: " + empName);
            Console.WriteLine("Employee Age: " + empAge);
            Console.WriteLine("Employee Designation: " + empDesignation);
        }
    }
    class Class_Tutorial6_1
    { 
        public static void Tutorial6_1Main()
        {
            IEmployee emp = new Employee3();
            emp.GetEmpDetails();
            emp.ShowEmpDetails();

            Console.ReadLine();
            Console.WriteLine("\nName:- khush dobariya , Enrollment:- 25SOECE13052");
        }

    }
}
