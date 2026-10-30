using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_practical
{
    interface IPersonalDetails
    {
        void GetPersonalDetails();
        void ShowPersonalDetails();
    }

    interface IProfessionalDetails
    {
        void GetProfessionalDetails();
        void ShowProfessionalDetails();
    }

    class Employee4 : IPersonalDetails, IProfessionalDetails
    {

        string name;
        int age;
        string designation;
        double salary;
        public void GetPersonalDetails()
        {
            Console.WriteLine("Enter Name: ");
            name = Console.ReadLine();

            Console.WriteLine("Enter Age: ");
            age = Convert.ToInt32(Console.ReadLine());
        }

        public void ShowPersonalDetails()
        {
            Console.WriteLine("Name: {0}", name);
            Console.WriteLine("Age: {0}", age);
        }


        public void GetProfessionalDetails()
        {
            Console.WriteLine("Enter Designation: ");
            designation = Console.ReadLine();

            Console.WriteLine("Enter Salary: ");
            salary = Convert.ToDouble(Console.ReadLine());
        }

        public void ShowProfessionalDetails()
        {
            Console.WriteLine("Designation: {0}", designation);
            Console.WriteLine("Salary: {0}", salary);
        }

        }

    class Class_Tutorial6_2
    {
        public static void Tutorial6_2Main()
        {
            Employee4 e  = new Employee4();

            e.GetPersonalDetails();
            e.ShowPersonalDetails();
            e.GetProfessionalDetails();
            e.ShowProfessionalDetails();
            Console.ReadLine();
            Console.WriteLine("\nName:- khush dobariya , Enrollment:- 25SOECE13052");
        }
    }
}
