using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingleDimensionalArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] marks = new int[5] { 85, 90, 78, 92, 88 };
            Console.WriteLine("Marks of the students: ");

            foreach(int mark in marks)
            {
                Console.WriteLine(mark);
            }
            Console.WriteLine("The Heighest mark is :" + marks.Max());
            Console.WriteLine("The Lowest mark is :" + marks.Min());
            Console.WriteLine("The Average mark is :" + marks.Average());
        }
    }
}
