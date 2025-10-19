using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дпмашна_19._10._2025
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vuvedi chislo on 1-4");
            int n=int.Parse(Console.ReadLine());
            switch (n)
            {
                case 1:
                    Console.WriteLine("Vuvedi chislo: ");
                    int a = int.Parse(Console.ReadLine());
                    if (a % a == 0 && a % 1 == 0)
                    {
                        Console.WriteLine("Chisloto e prost");
                    }
                    else
                    {
                        Console.WriteLine("Chisloto ne e prost");
                    }break;
                    
                case 2:
                    {
                        Console.WriteLine("Vuvedi chislo: ");
                        int b = int.Parse(Console.ReadLine());
                        int sum = b * (b + 1) / 2;
                        Console.WriteLine("Sumata na chislata ot 1 do " + b + " e: " + sum);
                    }break;
                    
                case 3:
                    {
                        Console.WriteLine("Vuvedi chislo: ");
                        int c = int.Parse(Console.ReadLine());
                        if (c > 0)
                        {
                            int sum2 = c * (c + 1) / 2;
                        }
                        else
                        {
                            Console.WriteLine("Chisloto ne e polojitelno");
                        }
                    } break;
               

            }

        }
    }
}
