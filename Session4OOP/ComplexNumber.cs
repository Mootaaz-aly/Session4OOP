using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session4OOP
{
    internal class ComplexNumber
    {
        //Properties
        public int Real { get; set; }
        public int Img { get; set; }

        //Methods
        public override string ToString()
        {
            return $"{Real} + {Img} i";
        }

        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber
            {
                Real = (a?.Real ?? 0) + (b?.Real??0),
                Img = (a?.Img ?? 0) + (b?.Img ?? 0)
            };
        }

        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber
            {
                Real = (a?.Real ?? 0) - (b?.Real ?? 0),
                Img = (a?.Img ?? 0) - (b?.Img ?? 0)
            };
        }
    }
}
