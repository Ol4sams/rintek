namespace rintek;

internal static class Geometry
{
    public static double CalculateCircleArea(double r)
        => Math.PI * Math.Pow(r, 2);

    public static double CalculateTriangleArea(double a, double b, double c)
    {
        double p = (a + b + c) / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    public static double CalculateSphereVolume(double r)
        => (4.0 / 3.0) * Math.PI * Math.Pow(r, 3);

    public static bool IsTrianglePossible(double a, double b, double c)
        => a + b > c && a + c > b && b + c > a;
}