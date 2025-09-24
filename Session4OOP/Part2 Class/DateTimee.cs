using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session4OOP.Part2_Class
{
    internal class DateTimee
    {
        public int HH { get; set; }
        public int MM { get; set; }
        public int SS { get; set; }

        public override string ToString()
        {
            if (HH < 10)
                if (MM < 10)
                    if (SS < 10)
                        return $"0{HH}:0{MM}:0{SS}";
                    else
                        return $"0{HH}:0{MM}:{SS}";
                else
                    return $"0{HH}:{MM}:{SS}";
            else
                return $"{HH}:0{MM}:{SS}";
        }
    }
}
