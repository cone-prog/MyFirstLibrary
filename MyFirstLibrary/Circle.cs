class Circle : IFigure
{
    public double Square { get; }
    public double Radius { get; private set; }

    public Circle(double radius)
    {
        Radius = radius;
        Square = GetSquare();
    }

    public double GetSquare()
    {
        return Math.PI * Radius * Radius;
    }
}