using System;

class Shape
{
    public virtual void CalculateArea()
    {
        Console.WriteLine("Calculating area of shape...");
    }
}
class Circle : Shape
{
    public double Radius;
    public Circle(double radius)
    {
        Radius = radius;
    }
    public override void CalculateArea()
    {
        double area = Math.PI * Radius * Radius;
        Console.WriteLine($"circle Area:{area:F2}");
    }
}
class Rectangle : Shape
{
    public double Length;
    public double Width;
    public Rectangle(double length, double width)
    {
        Length = length;
        Width = width;
    }
    public override void CalculateArea()
    {
        double area = Length * Width;
        Console.WriteLine($"Rectangle area: {area:F2}");
    }

}
class Triangle : Shape
{
    public double Base;
    public double Height;
    public Triangle(double b, double h)
    {
        Base = b;
        Height = h;
    }
    public override void CalculateArea()
    {
        double area = 0.5 * Base * Height;
        Console.WriteLine($"Triangle Area:{area:F2}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Shape s1 = new Circle(5);
        Shape s2 = new Rectangle(4, 6);
        Shape s3 = new Triangle(3, 7);
        s1.CalculateArea();
        s2.CalculateArea();
        s3.CalculateArea();
    }
}