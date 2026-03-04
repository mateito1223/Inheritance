namespace GeometricFigure;

public class Rhombus : Square
{

    // Fields
    private int _d1;
    private int _d2;

    // Constructors
    public Rhombus(string name, int a, int d1, int d2) : base(name, a)
    {
        D1 = d1;
        D2 = d2;
    }

    // Properties

    public int D1
    {
        get => _d1;
        set => _d1 = ValidateD1(value);
    }
    public int D2
    {
        get => _d2;
        set => _d2 = ValidateD2(value);
    }

    // Methods

    public override decimal GetArea() => (D1 * D2) / 2m;

    public override decimal GetPerimeter() => 4 * A;

    private int ValidateD1(int d1)
    {
        {
            if (d1 <= 0)
                throw new ArgumentException("La diagonal debe ser mayor que cero.");
        }
        return d1;
    }

    private int ValidateD2(int d2)
    {
        {
            if (d2 <= 0)
                throw new ArgumentException("La diagonal debe ser mayor que cero.");
        }
        return d2;
    }
}

