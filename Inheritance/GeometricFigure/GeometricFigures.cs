using System.Globalization;

namespace GeometricFigure;

    public abstract class GeometricFigures
    {

    // Fields

    // Constructors
    public GeometricFigures(string name)
    {
        Name = name;
    }
    // Properties
    public string Name 
    { 
        get; 
        set; 
    }

    // Methods
    public abstract decimal GetArea();
    
    public abstract decimal GetPerimeter();

    
public override string ToString()
{
    return string.Format(CultureInfo.InvariantCulture,"{0,-15} => Area......: {1,15:F5}    Perimeter: {2,15:F5}",Name,GetArea(),GetPerimeter());
}

}

