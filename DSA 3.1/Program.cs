using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    class Program
    {
        static void Main(string[] args)
        {
            /*
             * DSA Activity 3.1 - [Macaraeg, Lorena]
             */
            int[] scores = new int[10];
            int total = 0;
            for (int i = 0; i < 10; i++)
            {
                Console.Write("Enter score {0}: ", i + 1);
                scores[i] = int.Parse(Console.ReadLine());
                total = total + scores[i];

            }

            int average = total / 10;
            Console.WriteLine();
            Console.Write("Scores: ");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(scores[i] + " ");
            }
            Console.WriteLine();
            Console.WriteLine("Average score is " + average);

            if (average == 1)
            {
                Console.WriteLine("Remark: Poor");
            }
            else if (average == 2)
            {
                Console.WriteLine("Remark: Fair");
            }
            else if (average == 3)
            {
                Console.WriteLine("Remark: Good");
            }
            else
            {
                Console.WriteLine("Remark: Excellent");
            }
        }
    }
}
