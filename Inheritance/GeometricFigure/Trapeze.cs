namespace GeometricFigure;

    public class Trapeze : Triangle
    {
    // Fields
    private int _d;

    // Constructors
    public Trapeze(string name, int a, decimal b, decimal c, int d, int h) : base(name, a, b, c, h)
    {
        D = d;
    }

    // Properties
    public int D 
    { 
        get => _d; 
        set => _d = ValidateD(value); 
    }

    // Methods

    public override decimal GetArea() => (B + D) / 2 * H;

    public override decimal GetPerimeter() => A + B + C + D;

    private int ValidateD(int d)
    {
        {
            if (d <= 0)
                throw new ArgumentException("La diagonal debe ser mayor que cero.");
        }
        return d;
    }
}

