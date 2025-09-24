using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session4OOP
{
    internal class DerivedClass2:BaseClass
    {
        public static new void DisplayMessage()
        {
            Console.WriteLine("Message from DerivedClass2");
        }
    }
}
