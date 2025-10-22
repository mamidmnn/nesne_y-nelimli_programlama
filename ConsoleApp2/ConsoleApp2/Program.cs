using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            int i = 0;
            while (i < 101){
                i += 2;
                Console.WriteLine(i);
            }
            Console.ReadLine();
        }
    }
}
