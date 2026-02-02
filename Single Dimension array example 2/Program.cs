using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Dimension_array_example_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // initialising the array values
            int[] b = { 100, 200, 300 };

            Console.WriteLine("Elements in the array are :" );

            // Loop through the array using the for loop
            for (int i = 0; i < b.Length; i++) {
                Console.WriteLine(b[i]);
            }
        }
    }
}
