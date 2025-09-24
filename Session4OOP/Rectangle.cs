using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session4OOP
{
    internal class Rectangle
    {
        public int Height { get; set; }
        public int Width { get; set; }


        public Rectangle()
        {
            Height = Width = 0;
        }

        public Rectangle(int x , int y)
        {
            Height = x;
            Width = y;
        }

        public Rectangle(int x)
        {
            Height = Width = x;
        }

        public override string ToString()
        {
            return $"Height: {Height}, Width: {Width}";
        }
    }
}
