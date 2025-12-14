using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<int>number=new Queue<int>();
            number.Enqueue(6);
            number.Enqueue(7);
            number.Enqueue(67);
            Console.WriteLine("Chislata ot queue:");
            while (number.Count > 0)
            {
                Console.WriteLine(number.Dequeue());
            }
        }
    }
}
