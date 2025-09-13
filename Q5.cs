using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace T3
{
    internal class Q5
    {


        private String pcode; 
        private string pname; 
        private string mname;

        public Q5(String pcd, string pnm, string mnm)
        {
            pcode = pcd; 
            pname = pnm; 
            mname = mnm;
        }


        public void Display()
        {
            Console.WriteLine("\nProduct Code:= " + pcode); 
            Console.WriteLine("Product Name:= " + pname); 
            Console.WriteLine("Manufacturer Name:= " + mname);
        }
    }
    public class TestProduct
    {
        public static void Main(string[] args)
        {
            int n = args.Length;


            if (n < 3)
            {
                Console.WriteLine("Syntax Error\n"); 
                Console.WriteLine("Must Have THREE Arguments\n");
                Console.WriteLine("Please, Write as [csc TestProduct ProductCode ProductName Manufacturer]\n");
            }
            else

            {
                string pcd = args[0];
                string pnm = args[1];
                string mnm = args[2];

                Q5 p = new Q5(pcd, pnm, mnm);
                p.Display();

                Console.ReadLine();
            }
        }
    }
}
