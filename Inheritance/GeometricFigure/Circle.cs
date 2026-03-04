namespace GeometricFigure;

public class Circle : GeometricFigures
{
    // Fields
    private int _r;

    // Constructors
    public Circle(string name, int r) : base(name)
    {
        R = r;
    }

    // Properties
    public int R
    {
        get => _r;
        set => _r = (int)ValidateR(value);
    }

    // Methods
    public override decimal GetArea() => (decimal)(Math.PI * (R * R));
    public override decimal GetPerimeter() => (decimal)(Math.PI * (2 * R));
    private decimal ValidateR(int r)
    {
        {
            if (r <= 0)
                throw new ArgumentException("El lado debe ser mayor que cero.");
        }
        return r;
    }
}

