using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int sayi = 0 , fak=1;
            Console.WriteLine("sayi gir");
            sayi = Convert.ToInt32(Console.ReadLine());
            while( 1 <= sayi )
            {
                fak = sayi * fak;
                sayi--;

            }
            Console.WriteLine("=" + fak);
            Console.ReadLine();
        }
    }
}
