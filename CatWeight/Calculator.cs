using System.ComponentModel;

namespace CatWeight;

public static class Calculator
{
    [Description("Divides two values.")]
    public static double Divide([Description("The numerator to divide.")] double numerator, [Description("The denominator to divide by.")] double denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException("Denominator cannot be zero.");
        }
        return numerator / denominator;
    }

    [Description("Multiplies two values.")]
    public static double Multiply([Description("The first factor to multiply.")] double factorA, [Description("The second factor to multiply.")] double factorB)
    {
        return factorA * factorB;
    }

    [Description("Adds two values.")]
    public static double Sum([Description("The first value to add.")] double valueA, [Description("The second value to add.")] double valueB)
    {
        return valueA + valueB;
    }
}