using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad_5
{
    internal class Program
    {
        static void Oburnato(Queue<int>rev)
        {
            Stack<int> stack = new Stack<int>();   
            while(rev.Count > 0)
            {
                stack.Push(rev.Dequeue());
            }
            Console.WriteLine("obratno ");
            while(stack.Count > 0)
            {
                Console.WriteLine(stack.Pop());
            }
        }
        static void Main(string[] args)
        {
            Queue<int>queue=new Queue<int>();
            queue.Enqueue(1);
            queue.Enqueue(2);
            queue.Enqueue(3);
            Oburnato(queue);
        }
    }
}
