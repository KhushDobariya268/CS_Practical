using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace CS_practical
{
    public delegate void StudentDetails2();


    class Class_Tutorial6_4
    {
        public static void Tutorial6_4Main()
        {
            string name;
            string course;
            string semester;

            DisplayName();
            DisplayCourse();
            DisplaySemester();
        }

        public static void DisplayName()
        {
            Console.WriteLine("Enter Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Name: " + name);
        }
        public static void DisplayCourse()
        {
            Console.WriteLine("Enter Course:");
            string course = Console.ReadLine();
            Console.WriteLine("Course: " + course);
        }
        public static void DisplaySemester()
        {
            Console.WriteLine("Enter Semester:");
            string semester = Console.ReadLine();
            Console.WriteLine("Semester: " + semester);
        }

        public static void DisplayStudentDetails()
        {
            StudentDetails2 s;
            
            s = DisplayName;
            s += DisplayCourse;
            s += DisplaySemester;
            
            Console.WriteLine("\nName:- khush dobariya , Enrollment:- 25SOECE13052");

        }
    }
}