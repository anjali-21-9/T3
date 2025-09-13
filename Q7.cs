using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace T3
{
    internal class Q7
    {


        private string enrolmentNo; private string name;

        public string EnrolmentNo
        {
            get { return enrolmentNo; }
            set { enrolmentNo = value; }
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public Q7()
        {
            enrolmentNo = "Not Assigned"; 
            name = "Unknown";
        }
        public Q7(string enrolmentNo, string name)
        {
            this.enrolmentNo = enrolmentNo; 
            this.name = name;
        }
        public void Display()
        {
            Console.WriteLine("Enrolment No: " + EnrolmentNo); 
            Console.WriteLine("Name: " + Name);
        }
    }


    class b
    {
        static void Main(string[] args)
        {


            Q7 s1 = new Q7(); 
            s1.EnrolmentNo = "RK001"; 
            s1.Name = "abc"; 
            s1.Display(); 
            Console.WriteLine();
            Q7 s2 = new Q7("RK002", "xyz"); 
            s2.Display(); 
            Console.ReadLine();
        }
    }
}
