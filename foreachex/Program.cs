using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace foreachex
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = new int[10] { 10,20,30,40,50,60,70,80,90,100};
            foreach (int i in a)
            {
                Console.WriteLine(i);
            }
        }
    }
}
