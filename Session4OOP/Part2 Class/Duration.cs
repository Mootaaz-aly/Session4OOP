using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session4OOP.Part2_Class
{
    internal class Duration
    {
        
        #region Properties

        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        #endregion

        #region Constructors
        public Duration() { }
        public Duration(int hours, int minutes, int seconds)
        {
            /*if (minutes >= 60 || seconds >= 60)
            {
                minutes += (seconds / 60); seconds %= 60;
                hours   += (minutes / 60); minutes %= 60;
            }
            Hours = hours; Minutes = minutes; Seconds = seconds;*/

            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }
        public Duration(int seconds)
        {
            /*Hours = seconds / 3600; seconds %= 3600;
            Minutes = seconds / 60; seconds %= 60;
            Seconds = seconds % 60;*/

            Seconds = seconds;
        }

        #endregion

        #region Override System.Object Methods

        public override string ToString()
        {
            //Only Seconds Constructor Depends
            if(Hours == 0 && Minutes == 0)
            {
                Hours = Seconds / 3600; Seconds %= 3600;
                Minutes = Seconds / 60; Seconds %= 60;
                Seconds = Seconds % 60;
            }

            //Depends on the Other values
            if (Minutes >= 60 || Seconds >= 60)
            {
                Minutes += (Seconds / 60); Seconds %= 60;
                Hours += (Minutes / 60); Minutes %= 60;
            }


            //Printing Style
            if (Hours == 0)
                if (Minutes == 0)
                    return $"Seconds: {Seconds}";
                else
                    return $"Minutes: {Minutes},Seconds: {Seconds} ";
            else
                return $"Hours: {Hours},Minutes: {Minutes},Seconds: {Seconds}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Duration D)
            {
                if (Hours == D.Hours)
                {
                    if (Minutes == D.Minutes)
                        if (Seconds == D.Seconds)
                            return true;
                }     
                else
                    return false;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Hours, Minutes, Seconds);
        }

        #endregion

        #region Override Operators 

        public static Duration operator+ (Duration left, Duration right)
        {
            return new Duration()
            {           
                Hours = (left?.Hours ?? 0) + (right?.Hours ?? 0),
                Minutes = (left?.Minutes ?? 0) + (right?.Minutes ?? 0),
                Seconds = (left?.Seconds ?? 0) + (right?.Seconds ?? 0),
            };
        }

        public static Duration operator +(Duration left, int seconds)
        {
            return new Duration()
            {
                Hours = (left?.Hours ?? 0),
                Minutes = (left?.Minutes ?? 0),
                Seconds = (left?.Seconds ?? 0) + seconds,
            };
        }

        public static Duration operator +(int seconds, Duration right)
        {
            return new Duration()
            {
                Hours = (right?.Hours ?? 0),
                Minutes = (right?.Minutes ?? 0),
                Seconds = (right?.Seconds ?? 0) + seconds,
            };
        }

        public static Duration operator ++(Duration D)
        {
            return new Duration()
            {
                Hours = D?.Hours ?? 0,
                Minutes = (D?.Minutes ?? 0) + 1,
                Seconds = D?.Seconds ?? 0
            };
        }

        public static Duration operator --(Duration D)
        {
            return new Duration()
            {
                Hours = D?.Hours ?? 0,
                Minutes = (D?.Minutes ?? 0) - 1,
                Seconds = D?.Seconds ?? 0
            };
        }

        public static bool operator > (Duration left, Duration right)
        {
            if ((left?.Hours ?? 0) == (right?.Hours ?? 0))
                if ((left?.Minutes ?? 0) == (right?.Minutes ?? 0))
                    return (left?.Seconds ?? 0) > (right?.Seconds ?? 0);
                else
                    return (left?.Minutes ?? 0) > (right?.Minutes ?? 0);
            else
                return (left?.Hours ?? 0) > (right?.Hours ?? 0);
        }

        public static bool operator <(Duration left, Duration right)
        {
            if ((left?.Hours ?? 0) == (right?.Hours ?? 0))
                if ((left?.Minutes ?? 0) == (right?.Minutes ?? 0))
                    return (left?.Seconds ?? 0) < (right?.Seconds ?? 0);
                else
                    return (left?.Minutes ?? 0) < (right?.Minutes ?? 0);
            else
                return (left?.Hours ?? 0) < (right?.Hours ?? 0);
        }

        public static bool operator ==(Duration left, Duration right)
        {
            return (((left?.Hours ?? 0) == (right?.Hours ?? 0) && (left?.Minutes ?? 0) == (right?.Minutes ?? 0)) && (left?.Seconds ?? 0) == (right?.Seconds ?? 0));
        }

        public static bool operator !=(Duration left, Duration right)
        {
            return (((left?.Hours ?? 0) != (right?.Hours ?? 0) && (left?.Minutes ?? 0) != (right?.Minutes ?? 0)) && (left?.Seconds ?? 0) != (right?.Seconds ?? 0));
        }

        public static bool operator <=(Duration left, Duration right)
        {
            return (left == right || left < right);
        }

        public static bool operator >=(Duration left, Duration right)
        {
            return (left == right || left > right);
        }

        public static bool operator true(Duration D)
        {
            int temp = D.Seconds;
            temp += D.Minutes * 60;
            temp += D.Minutes * 3600;
            return (temp > 0);
        }

        public static bool operator false(Duration D)
        {
            int temp = D.Seconds;
            temp += D.Minutes * 60;
            temp += D.Minutes * 3600;
            return (temp == 0);
        }

        public static explicit operator DateTimee(Duration D)
        {
            return new DateTimee()
            {
                HH = D?.Hours??0,
                MM = D?.Minutes??0,
                SS = D?.Seconds??0
            };
        }



        #endregion

    }
}
