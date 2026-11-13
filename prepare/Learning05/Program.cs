using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // test the square by itself first
        Square testSquare = new Square("Red", 3);
        Console.WriteLine(testSquare.GetColor());
        Console.WriteLine(testSquare.GetArea());
        Console.WriteLine();

        // put all the shapes in one list
        List<Shape> shapes = new List<Shape>();

        shapes.Add(new Square("Red", 3));
        shapes.Add(new Rectangle("Blue", 4, 5));
        shapes.Add(new Circle("Green", 6));

        // same line of code calls a different GetArea for each shape
        foreach (Shape shape in shapes)
        {
            string color = shape.GetColor();
            double area = Math.Round(shape.GetArea(), 2);

            Console.WriteLine("The " + color + " shape has an area of " + area + ".");
        }
    }
}
