using System.Collections;
using System.ComponentModel.DataAnnotations;

interface IShape
{
    string Name { get; }
    double Area();
}

class Circle : IShape
{
    private readonly double _radius;

    public string Name => "Circle";

    public Circle(double radius)
    {
        _radius = radius;
    }

    public double Area() 
    {
        return Math.PI * Math.Pow(_radius, 2);
    }
}

class Rectangle : IShape
{
    private readonly double _width;

    private readonly double _height;
    public string Name => "Rectangle";

    public Rectangle(double width, double height)
    {
        _width = width;

        _height = height;
    }
    public double Area()
    {
        return _width * _height;
    }

}

class Triangle : IShape 
{
    private readonly double _b;

    private readonly double _height;

    public string Name => "Triangle";

    public Triangle(double b, double height)
    {
        _b = b;

        _height = height;
    }

    public double Area()
    {
        return 0.5 * _b * _height;
    }

}

class Program 
{
    static void Main(string[] args) 
    {
        List<IShape> shapes = [new Circle(79.0), new Rectangle(67.2, 89.0), new Triangle(56.1, 87.1)];

        foreach (var shape in shapes) 
        {
            Console.WriteLine($"{shape.Name}: {shape.Area():F2}");
        }

        var biggest = Largest(shapes);
        Console.WriteLine(biggest is null ? "none" : $"{biggest.Name}: {biggest.Area():F2}");

    }

    public static IShape? Largest(IEnumerable<IShape>? shapes)
    {
        if (shapes == null) 
        {
            return null;
        }

        IShape? best = null;
        var big = double.MinValue;

        foreach (IShape s in shapes) 
        {
            if (s.Area() > big) 
            {
                best = s;
                big = s.Area();
            }
        }

        return best;

    }
}
