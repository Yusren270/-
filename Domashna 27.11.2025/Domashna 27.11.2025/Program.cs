using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domashna_27._11._2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] n = Console.ReadLine().Split(' ').ToArray();
            Stack<string> n2 = new Stack<string>(n.Reverse());
            int eq = int.Parse(n2.Pop());
            string a;
            while (n2.Count > 0)
            {
                string c = n2.Pop();
                switch (c)
                {
                    case ("+"):
                        {
                            a = n2.Pop();
                            eq += int.Parse(a);
                            break;
                        }
                    case ("-"):
                        {
                            a = n2.Pop();
                            eq -= int.Parse(a);
                            break;
                        }
                    default:
                        Console.WriteLine("Neshto ne e nared"); break;
                }
            }
            Console.WriteLine("sum is:"+ eq);


        }
    }
}
