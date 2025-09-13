using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T3
{
    internal class Q1
    {
        private string name; private int age;

        private double percentage;



        public void SetData(string studentName, int studentAge, double studentPercentage)
        {
            name = studentName; 
            age = studentAge;
            percentage = studentPercentage;
        }



        public void DisplayData()
        {
            Console.WriteLine("Name: " + name); 
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Percentage: " + percentage); 
            Console.WriteLine("--------------------------------------");
        }
    }
    class Demo
    {
        public Demo()
        {
        }


        static void Main(string[] args)

        {


            Q1 student1 = new Q1(); Q1 student2 = new Q1();



            student1.SetData("Anjali", 20, 95.5);
            student2.SetData("Gracy", 22, 91.2);


            Console.WriteLine("Student 1 Details:"); 
            student1.DisplayData();

            Console.WriteLine("Student 2 Details:"); 
            student2.DisplayData();
        }

    }
}
