using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("vuvedete nqkakvo chislo: ");
            int n=int.Parse(Console.ReadLine());
            Stack<int>name=new Stack<int>();
            while (n > 0)
            { 
              name.Push(n%2);
                n /= 2;
            }
            Console.WriteLine("dvoichno ");
            while(name.Count>0)
                Console.WriteLine(name.Pop());
        }
    }
}
