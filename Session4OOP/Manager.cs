using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session4OOP
{
    internal class Manager : Employee
    {
        //Static polymorphism (Method Hiding)
        /*public new void Work()   
        {
            Console.WriteLine("Manager is managing");
        }*/

        //Dynamic polymorphism (Method Overriding)
        public override void Work()
        {
            Console.WriteLine("Manager is managing");
        }
    }
}
