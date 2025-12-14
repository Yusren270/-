using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("vuvedi: ");
            string input = Console.ReadLine();
            Stack<char> stack = new Stack<char>();
            bool b = true;
            foreach (char c in input)
            { 
              if(c=='(' || c=='[' || c=='{')
                {
                    stack.Push(c);
                }
              else if(c==')' || c==']' || c=='}')
                {
                    if(stack.Count==0)
                    {
                        b = false;
                        break;
                    }
                    char open = stack.Pop();
                    if ((open == '(' && c != ')') || (open == '[' && c != ']') || (open == '{' && c != '}'))
                    {
                        b = false;
                        break;
                    }
                }
            }
            if (stack.Count != 0) b = false;
            if(b) Console.WriteLine("balansirani");
            else Console.WriteLine("ne balansirani");
        }
    }
}
