using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverridding_Inheritance
{
    internal class parent
    {
        // Virtyual method in parent class
        public virtual void sum()
        {
            int x = 10, y = 20, z;
            z = x + y;
            Console.WriteLine("Sum in parent class: " + z);
        }
        public void display()
        {
                       Console.WriteLine("Display method in parent class");
        }
    }
}
