using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace T3
{
    internal class Q6
    {
        private double length;


        public Q6()
        {


            length = 10;



            Console.WriteLine("Object is being created, length = " + length);
        }


        public void setLength(double len)
        {


            length = len;
        }


        public double getLength()
        {


            return length;
        }
    }


    class TestLine
    {
        static void Main(string[] args)
        {
            Q6 line = new Q6();



            Console.WriteLine("Length of line : {0}", line.getLength());



            line.setLength(6);


            Console.WriteLine("Length of line : {0}", line.getLength());


            Console.ReadKey();
        }
    }
}
