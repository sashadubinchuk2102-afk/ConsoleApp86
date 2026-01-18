namespace ConsoleApp8
{
    abstract class GeometricFigure
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();

        public virtual void Print()
        {
            Console.WriteLine(
                $"Area: {GetArea():F2}, Perimeter: {GetPerimeter():F2}"
            );
        }
    }
    class Triangle : GeometricFigure
    {
        private double a, b, c;

        public double A
        {
            get { return a; }
            set { a = value > 0 ? value : 0; }
        }

        public double B
        {
            get { return b; }
            set { b = value > 0 ? value : 0; }
        }

        public double C
        {
            get { return c; }
            set { c = value > 0 ? value : 0; }
        }

        public Triangle(double a, double b, double c)
        {
            A = a; B = b; C = c;

            if (A + B <= C || A + C <= B || B + C <= A)
                A = B = C = 0;
        }

        public override double GetPerimeter()
        {
            return A + B + C;
        }

        public override double GetArea()
        {
            double p = GetPerimeter() / 2;
            return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
        }

        public override void Print()
        {
            Console.WriteLine($"Triangle: A={A}, B={B}, C={C}");
            base.Print();
        }
    }
    class Square : GeometricFigure
    {
        private double side;

        public double Side
        {
            get { return side; }
            set { side = value > 0 ? value : 0; }
        }

        public Square(double side)
        {
            Side = side;
        }

        public override double GetPerimeter()
        {
            return 4 * Side;
        }

        public override double GetArea()
        {
            return Side * Side;
        }

        public override void Print()
        {
            Console.WriteLine($"Square: Side={Side}");
            base.Print();
        }
    }
    class Rhombus : GeometricFigure
    {
        private double side, height;

        public double Side
        {
            get { return side; }
            set { side = value > 0 ? value : 0; }
        }

        public double Height
        {
            get { return height; }
            set { height = value > 0 ? value : 0; }
        }

        public Rhombus(double side, double height)
        {
            Side = side;
            Height = height;
        }

        public override double GetPerimeter()
        {
            return 4 * Side;
        }

        public override double GetArea()
        {
            return Side * Height;
        }

        public override void Print()
        {
            Console.WriteLine($"Rhombus: Side={Side}, Height={Height}");
            base.Print();
        }
    }
    class Rectangle : GeometricFigure
    {
        private double a, b;

        public double A
        {
            get { return a; }
            set { a = value > 0 ? value : 0; }
        }

        public double B
        {
            get { return b; }
            set { b = value > 0 ? value : 0; }
        }

        public Rectangle(double a, double b)
        {
            A = a;
            B = b;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }

        public override double GetArea()
        {
            return A * B;
        }

        public override void Print()
        {
            Console.WriteLine($"Rectangle: A={A}, B={B}");
            base.Print();
        }
    }
    class Parallelogram : GeometricFigure
    {
        private double a, b, h;

        public double A
        {
            get { return a; }
            set { a = value > 0 ? value : 0; }
        }

        public double B
        {
            get { return b; }
            set { b = value > 0 ? value : 0; }
        }

        public double Height
        {
            get { return h; }
            set { h = value > 0 ? value : 0; }
        }

        public Parallelogram(double a, double b, double h)
        {
            A = a;
            B = b;
            Height = h;
        }

        public override double GetPerimeter()
        {
            return 2 * (A + B);
        }

        public override double GetArea()
        {
            return A * Height;
        }

        public override void Print()
        {
            Console.WriteLine($"Parallelogram: A={A}, B={B}, Height={Height}");
            base.Print();
        }
    }
    class Trapezoid : GeometricFigure
    {
        private double a, b, h;

        public double A
        {
            get { return a; }
            set { a = value > 0 ? value : 0; }
        }

        public double B
        {
            get { return b; }
            set { b = value > 0 ? value : 0; }
        }

        public double Height
        {
            get { return h; }
            set { h = value > 0 ? value : 0; }
        }

        public Trapezoid(double a, double b, double h)
        {
            A = a;
            B = b;
            Height = h;
        }

        public override double GetPerimeter()
        {
            return A + B + 2 * Math.Sqrt(Math.Pow((B - A) / 2, 2) + Height * Height);
        }

        public override double GetArea()
        {
            return (A + B) / 2 * Height;
        }

        public override void Print()
        {
            Console.WriteLine($"Trapezoid: A={A}, B={B}, Height={Height}");
            base.Print();
        }
    }
    class Circle : GeometricFigure
    {
        private double r;

        public double Radius
        {
            get { return r; }
            set { r = value > 0 ? value : 0; }
        }

        public Circle(double r)
        {
            Radius = r;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * Radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override void Print()
        {
            Console.WriteLine($"Circle: Radius={Radius}");
            base.Print();
        }
    }

    class Ellipse : GeometricFigure
    {
        private double a, b;

        public double A
        {
            get { return a; }
            set { a = value > 0 ? value : 0; }
        }

        public double B
        {
            get { return b; }
            set { b = value > 0 ? value : 0; }
        }

        public Ellipse(double a, double b)
        {
            A = a;
            B = b;
        }

        public override double GetPerimeter()
        {
            return Math.PI * (3 * (A + B) - Math.Sqrt((3 * A + B) * (A + 3 * B)));
        }

        public override double GetArea()
        {
            return Math.PI * A * B;
        }

        public override void Print()
        {
            Console.WriteLine($"Ellipse: A={A}, B={B}");
            base.Print();
        }
    }
        internal class Program
    {
        static void Main(string[] args)
        {
                GeometricFigure[] figures =
                    {
                new Triangle(3,4,5),
                new Square(5),
                new Rhombus(4,3),
                new Rectangle(4,6),
                new Parallelogram(5,3,4),
                new Trapezoid(4,8,3),
                new Circle(5),
                new Ellipse(4,2)
            };

                foreach (var f in figures)
                {
                    f.Print();
                }
            }
    }
}
