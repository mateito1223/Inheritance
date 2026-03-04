namespace GeometricFigure;

    public class Rectangle : Square
    {
    // Fields
    private decimal _b;

    // Constructors
    public Rectangle(string name, decimal a, decimal b) : base(name, a)
    {
        B = b;
    }
    // Properties
    public decimal B 
    { 
        get => _b; 
        set => _b = ValidateB(value); 
    }

    // Methods

    public override decimal GetArea() => A * B;

    public override decimal GetPerimeter() => 2 * (A + B);

    private decimal ValidateB(decimal b)
    {
        {
            if (b <= 0)
                throw new ArgumentException("El lado debe ser mayor que cero.");
        }
        return b;
    }

}

