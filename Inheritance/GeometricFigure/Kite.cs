namespace GeometricFigure;

    public class Kite : Rhombus
    {
    // Fileds
    private int _b;

    // Constructors
    public Kite(string name, int a, int d1, int d2, int b) : base(name, a, d1, d2)
    {
        B = b;
    }


    // Properties
    public int B 
    { 
        get => _b; 
        set => _b = ValidateB(value); 
    }
    // Methods

    public override decimal GetArea() => (D1 * D2) / 2m;

    public override decimal GetPerimeter() => 2 * (A + B);
    
    private int ValidateB(int b)
    {
        {
            if (b <= 0)
                throw new ArgumentException("El lado debe ser mayor que cero.");
        }
        return b;
    }
}

