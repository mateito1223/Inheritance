namespace GeometricFigure;

    public class Square : GeometricFigures
    {
    // Fields
    private decimal _a;


    // Constructors
    public Square(string name, decimal a) : base(name)
    {
        A = a;
    }

    // Properties
    public decimal A 
    { 
        get => _a; 
        set => _a = ValidateA(value); 
    }

    // Methods
    public override decimal GetArea() => A * A;
    

    public override decimal GetPerimeter() => 4 * A;
    

    private decimal ValidateA(decimal a)
    {
        {
            if (a <= 0)
                throw new ArgumentException("El lado debe ser mayor que cero.");
        }
        return a;
    }
}

