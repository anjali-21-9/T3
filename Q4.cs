using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class Q4
    {
        private int rollNo; 
        private string name; 
        private string course;



        public int RollNo
        {
            get { return rollNo; }
            set { rollNo = value; }
        }


        public string Name
        {
            get { return name; }
            set { name = value; }
        }


        public string Course
        {
            get { return course; }
            set { course = value; }
        }



        public Q4(int roll, string name, string course)

        {
            this.rollNo = roll; 
            this.name = name; 
            this.course = course;
        }



        public void Display()
        {
            Console.WriteLine($"Roll No: {rollNo}, Name: {name}, Course: {course}");
        }
    }


    class a
    {
        static void Main(string[] args)
        {


            Q4[] students = new Q4[5];



            students[0] = new Q4(101, "Anjali", "Computer Science"); 
            students[1] = new Q4(102, "Gracy", "Information Technology"); 
            students[2] = new Q4(103, "Vishva", "Electronics");
            students[3] = new Q4(104, "Nensi", "Mechanical"); 
            students[4] = new Q4(105, "Dashvi", "Civil Engineering");

            Console.WriteLine("=== List of Students ==="); 
            foreach (Q4 s in students)
            {
                s.Display();
            }
        }

    }
}
