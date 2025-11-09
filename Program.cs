using System.Security.Cryptography.X509Certificates;

namespace ritangleproblem6;

class Program
{
    static void Main(string[] args)
    {
        int x1 = int.Parse(Console.ReadLine());
        int y1 = int.Parse(Console.ReadLine());
        int x2 = int.Parse(Console.ReadLine());
        int y2 = int.Parse(Console.ReadLine());
        int x3 = int.Parse(Console.ReadLine());
        int y3 = int.Parse(Console.ReadLine());

        double? area = new Triangle(new Point(x1, y1), new Point(x2, y2), new Point(x3, y3)).GetArea();
        Console.WriteLine(area);
        
    }

    public record Point(double X, double Y);

    public record Side(Point Point1, Point Point2)
    {
        public double Length = Math.Sqrt(Math.Pow(Point1.Y - Point2.Y, 2) + Math.Pow(Point1.X - Point2.X, 2));

        public double? Gradient()
        {
            if (Point2.X - Point1.X == 0) return null;
            return (Point2.Y - Point1.Y) / (Point2.X - Point1.X);
        }
}

    public record Triangle(Point Point1, Point Point2, Point Point3)
    {
        private Side _side1 = new (Point1, Point2);
        private Side _side2 = new (Point2, Point3);
        private Side _side3 = new (Point3, Point1);
        
        public double? GetArea()
        {
            Console.WriteLine(_side1);
            Console.WriteLine(_side2);
            Console.WriteLine(_side3);
            
            if ((!_side1.Gradient().HasValue && _side2.Gradient() == 0) || (!_side2.Gradient().HasValue && _side1.Gradient() == 0) || (_side1.Gradient() * _side2.Gradient() == -1))
            {
                return (0.5 * _side1.Length * _side2.Length);
            }
            if (_side2.Gradient() * _side3.Gradient() == -1)
            {
                return (0.5 * _side2.Length * _side3.Length);
            }
            if (_side3.Gradient() * _side1.Gradient() == -1)
            {
                return (0.5 * _side3.Length * _side1.Length);
            }
            
            Console.WriteLine("None of these lines are perpendicular- calculator currently only accepts right angled triangles.");
            return null;
        }
    }
}