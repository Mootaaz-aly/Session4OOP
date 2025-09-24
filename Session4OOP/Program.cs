using Session4OOP.Part2_Class;


namespace Session4OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part1

            #region Question 1

            //Write a class named Calculator that contains a method named Add.Overload the Add method

            /*int a = 10, b = 5, c = 20; double x = 10.2, y = 7.3;
            Console.WriteLine($"Two Integers Method: {a} and {b}: {Calculator.Add(a, b)}");
            Console.WriteLine($"Three Integers Method: {a} and {b} and {c}: {Calculator.Add(a, b, c)}");
            Console.WriteLine($"Two Double Method: {x} and {y}: {Calculator.Add(x, y)}");*/

            #endregion

            #region Question 2

            //Create a class named Rectangle with the following constructors

            /*Rectangle rec1 = new Rectangle();
            Console.WriteLine($"Parameter-less Constructor: {rec1}"); Console.WriteLine();

            int a = 5, b = 10;  Rectangle rec2 = new Rectangle(a,b); 
            Console.WriteLine($"Constructor with two integers {a} and {b}: {rec2}"); Console.WriteLine();

            Rectangle rec3 = new Rectangle(a);
            Console.WriteLine($"Constructor with one integer {a}: {rec3}");*/




            #endregion

            #region Question 3

            /*Define a class Complex Number that represents a complex number with real and imaginary parts.
            Overload the +, - operator to add and subtract two complex numbers.*/

            /*ComplexNumber cn1 = new ComplexNumber { Real = 8, Img = 2 };
            ComplexNumber cn2 = new ComplexNumber { Real = 3, Img = 1 };

            Console.WriteLine($"CN1: {cn1}\nCN2: {cn2}");
            Console.WriteLine("===================================");
            Console.WriteLine($"CN1 + CN2 : {cn1 + cn2}");
            Console.WriteLine($"CN1 - CN2 : {cn1 - cn2}");*/


            #endregion

            #region Question 4

            //Create a base class named Employee with method That Work as it prints    "Employee is  working".
            //Create a derived class named Manager that overrides the Work method to print "Manager is managing". 

            /*Console.Write("Emplyee Work() Method: ");
            Employee Emp= new Employee(); Emp.Work();

            Console.Write("Manger Work() Method: ");
            Manager Man = new Manager(); Man.Work();*/


            #endregion

            #region Question 5

            /*
            a) Create a base class BaseClass with a virtual method DisplayMessage that prints  "Message from BaseClass".
            b) Create a derived class DerivedClass1 that overrides the DisplayMessage method using the override keyword.
            C) Create another derived class DerivedClass2 that hides the DisplayMessage method using the new keyword.
            */

            /*BaseClass BC = new BaseClass();
            BC.DisplayMessage(); //Base Class, can't call Method directly from class because it's virtual to be avilable for override

            DerivedClass1 DC1 = new DerivedClass1();
            DC1.DisplayMessage(); //Making Dynamic Polymerphism using (override), Can't call Method directly because it's override

            DerivedClass2.DisplayMessage(); //Making Static Polymerphism using (new), We only hide the method, so can call direct forom class*/


            #endregion

            #endregion

            #region Part2

            #region Question 1

            /*Duration D = new Duration(0,59,60);
            Console.WriteLine(D);*/

            /*D3 = D1 + D2
        	D3 = D1 + 7800
        	D3 = 666 + D3
        	D3 = ++D1(Increase One Minute)
    	    D3 = --D2(Decrease One Minute)
    	    D1 = D1 - D2
    	    If(D1 > D2)
            If(D1 <= D2)
	        If(D1)
	        DateTime Obj = (DateTime)D1*/

            Duration D1 = new Duration(3600);
            Console.WriteLine($"D1 is {D1}");
            Duration D2 = new Duration(7800);
            Console.WriteLine($"D2 is {D2}");
            Duration D3 = new Duration(666);

            Console.WriteLine("======================");

            Console.WriteLine($"D3 = D1 + D2: {D3 = D1 + D2}");
            Console.WriteLine($"D3 = D1 + 7800: {D3 = D1 + 7800}");
            Console.WriteLine($"D3 = 666 + D3: {D3 = 666 + D3}");
            Console.WriteLine($"D3 = ++D1: {D3 = ++D1}");
            Console.WriteLine($"D3 = --D2: {D3 = --D2}");
            Console.WriteLine($"If(D1 > D2): {D1 > D2}");
            Console.WriteLine($"If(D1 <= D2): {D1 <= D2}");
            if(D1)
                Console.WriteLine("If(D1) is true");
            DateTimee dt = new DateTimee();
            dt = (DateTimee)D1;
            Console.WriteLine($"DateTime Obj = (DateTime)D1: {dt}");

            #endregion

            #endregion

        }
    }
}
