namespace GeometricFigure;

    public class Triangle : Rectangle
    {
    // Fields
    private decimal _c;
    private int _h;

    // Constructors
    public Triangle(string name, decimal a, decimal b, decimal c, int h) : base(name, a, b)
    {
        C = c;
        H = h;
    }

    // Properties
    public decimal C 
    { 
        get => _c; 
        set => _c = ValidateC(value); 
    }
    public int H 
    { 
        get => _h; 
        set => _h = ValidateH(value); 
    }
    // Methods
        public override decimal GetArea() => (B * H) / 2m;
    
        public override decimal GetPerimeter() => A + B + C;

    private decimal ValidateC(decimal c)
    {
        {
            if (c <= 0)
                throw new ArgumentException("El lado debe ser mayor que cero.");
        }
        return c;
    }

    private int ValidateH(int h)
    {
        {
            if (h <= 0)
                throw new ArgumentException("La altura debe ser mayor que cero.");
        }
        return h;
    }
}

