using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodOverridding_Inheritance
{
    internal class child:parent
    {
        // If you want to implement overridding 2 classes required(parent and child)
        // Parent class method should be virtual
        // Child class method should be override
        //Without Inheritance we can't implement method overridding
        //Same Method name, same number of parameters and same data types of parameters we will use in parent and child class
        //Compiler always first check overridden method in child class first
        //if there is no override keyword in child class it will call the parent class virtual method.

        //To Override the method is optional(Not Mandatory)
        /*public override void sum()
        {
            base.sum(); // calling parent class method
            int a = 30, b = 40, c;
            c = a + b;
            Console.WriteLine("Sum in child class: " + c);
        }*/

        // Why do we use Method Overridding concept?
        //Overriding is used for runtime polymorphism(dynamic method binding).
        //👉 Which method will run is decided at runtime, not compile time.
        //✅ to change parent class method behavior in child class
        //✅ to achieve runtime polymorphism
        //✅ to call correct method based on object type using base reference
}

}
