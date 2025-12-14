using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework_14._12._2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string>fruits=new Stack<string>();
            fruits.Push("Krastavica");
            fruits.Push("Banan");
            fruits.Push("Praskova");
            Console.WriteLine("Steka naobratno:");
            while (fruits.Count > 0)
            {
                Console.WriteLine(fruits.Pop());
            }
        }
    }
}
