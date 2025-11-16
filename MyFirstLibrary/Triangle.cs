class Triangle : IFigure
{
    public double Square { get; }
    private double A { get; }
    private double B { get; }
    private double C { get; }
    public Triangle(double a, double b, double c)
    {
        A = a;
        B = b;
        C = c;
        Square = GetSquare();
    }
    public double GetSquare()
    {
        var p = (A + B + C) / 2;
        return Math.Sqrt(p * (p - A) * (p - C) * (p - B));
    }

    public bool IsTriangle()
    {
        return A + B > C && C + B > A && A + C > B;
    }
}