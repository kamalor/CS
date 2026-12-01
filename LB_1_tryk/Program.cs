
namespace LB_1_tryk;

public class Program
{
    public static void Main()
    {

        double a = 3;
        double b = 4;
        double c = 5;

        PrintTrykInfo(a, b, c);
    }
    public static bool AreSidesDodat(double a, double b, double c)
    {
        return a > 0 && b > 0 && c > 0;
    }

    public static bool TrykExist(double a, double b, double c)
    {
        return AreSidesDodat(a, b, c) && a + b > c && a + c > b && b + c > a;
    }

    public static bool AreEq(double first, double second)
    {
        return first == second;
    }

    public static double GetPer(double a, double b, double c)
    {
        return a + b + c;
    }

    public static double GetArea(double a, double b, double c)
    {       double p = GetPer(a, b, c) / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    public static bool IsRiv(double a, double b, double c)
    {
        return AreEq(a, b) && AreEq(a, c);
    }

    public static bool IsRivnobed(double a, double b, double c)
    {
        return AreEq(a, b) || AreEq(a, c) || AreEq(b, c);
    }

    public static bool IsPriamokutTryk(double a, double b, double c)
    {
        return AreEq(a * a + b * b, c * c) || AreEq(a * a + c * c, b * b) || AreEq(b * b + c * c, a * a);
    }
    public static string GetTrykType(double a, double b, double c)
    {
        bool rivnobed = IsRivnobed(a, b, c);
        bool priamokut = IsPriamokutTryk(a, b, c);

        if (IsRiv(a, b, c))
        {
            return "rivnostoronnii";
        }

        if (rivnobed && priamokut) {
            return "rivnobedrenyi, priamokutnyi";
        }
        if (rivnobed)
        {
            return "rivnobedrenyi";
        }

        if (priamokut)
        {
            return "priamokutnyi";}

        return "riznostoronnii";
    }

    public static void PrintTrykInfo(double a, double b, double c)
    {
        Console.WriteLine($"Storona: a = {a}, b = {b}, c = {c}");

        if (!AreSidesDodat(a, b, c))
        {
            Console.WriteLine("Error: usi storony povynni buty dodatnymy!");
            return;
        }

        if (!TrykExist(a, b, c))
        {
            Console.WriteLine("Error: trykutnyk z takymy storonamy ne isnuie!");
            return;
        }

        double perymetr = GetPer(a, b, c);
        double area = GetArea(a, b, c);
        Console.WriteLine($"Perymetr: {perymetr}");
        Console.WriteLine($"Ploshcha za Herona: {area}");
        Console.WriteLine($"Vyd trykutnyka: {GetTrykType(a, b, c)}");
    }
}
