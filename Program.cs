using System;

namespace ShapeDemo
{
    // Base class
    class Shape
    {
        public string Name { get; set; }

        public Shape(string name) // constructor
        {
            Name = name;
        }

        // Method Overloading
        public void Area(int side)
        {
            Console.WriteLine($"Area of square: {side * side}");
        }

        public void Area(int length, int breadth)
        {
            Console.WriteLine($"Area of rectangle: {length * breadth}");
        }

        // Virtual method (can be overridden)
        public virtual void Show()
        {
            Console.WriteLine($"This is a shape: {Name}");
        }
    }

    // Derived class (Inheritance)
    class Circle : Shape
    {
        public int Radius { get; set; }

        public Circle(string name, int radius) : base(name)//base(name) calls Shape’s constructor to set Name
        {
            Radius = radius;
        }

        // Method Overriding
        public override void Show()
        {
            Console.WriteLine($"This is a Circle named {Name} with radius {Radius}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Base class object
            Shape shape = new Shape("Generic Shape");
            shape.Area(5);                // Overloading - square
            shape.Area(4, 6);             // Overloading - rectangle
            shape.Show();                 // Base version
            Console.WriteLine();

            // Derived class object
            Circle circle = new Circle("MyCircle", 7);
            circle.Show();                // Overridden method
        }
    }
}
