using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverridding_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            child c1 = new child();
            c1.sum(); // calling overridden method
            c1.display(); // calling parent class method    
            c1.sum();
            Console.ReadLine();
        }
    }
}
