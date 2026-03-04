using System.Xml.Linq;

namespace GeometricFigure;

    public class Parallelogram : Rectangle
    {
    // Fields
    private decimal _h;

    // Constructors
    public Parallelogram(string name, decimal h, decimal a, decimal b) : base(name, a, b)
    {
        H = h;
    }

    // Properties
    public decimal H 
    { 
        get => _h; 
        set => _h = ValidateH(value); 
    }

    // Methods

    public override decimal GetArea() => B * H;

    public override decimal GetPerimeter() => 2 * (A + B);


    private decimal ValidateH(decimal h)
    {
        {
            if (h <= 0)
                throw new ArgumentException("La altura debe ser mayor que cero.");
        }
        return h;
    }


}

