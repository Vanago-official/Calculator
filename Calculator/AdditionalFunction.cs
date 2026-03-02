namespace Calculator;

public class AditionalFunction
{
    public static double MyMax(double a, double b)
    {
        if (a > b) return a;
        return b;
    }

    private static double Factorial(int n)
    {
        double res = 1;
        for (int i = 2; i <= n; i++) res *= i;
        return res;
    }

    public static double MySin(double x, int accuracy = 10)
    {
        x = x % (2 * Math.PI);

        double result = 0;
        for (int n = 0; n < accuracy; n++)
        {
            int power = 2 * n + 1;
            double term = Calculator.Power(x, power) / Factorial(power);

            if (n % 2 == 0)
                result += term;
            else
                result -= term;
        }

        return result;
    }

    public static double MyCos(double x)
    {
        x = x % (2 * Math.PI);

        double result = 0;
        double term = 1;
        for (int n = 0; n < 20; n++)
        {
            result += term;
            term *= -x * x / ((2 * n + 1) * (2 * n + 2));
        }

        return result;
    }

    public static MyList Converter(MyList tokens)
    {
        MyList result = new();

        for (int i = 0; i < tokens.Count(); i++)
        {
            var item = tokens[i];

            switch (item)
            {
                case "s":
                    string nextSItem = tokens[i + 2];
                    double processedSItem = MySin(double.Parse(nextSItem));
                    result.Append(Convert.ToString(processedSItem));

                    i += 3;
                    break;
                case "c":
                    string nextCItem = tokens[i + 2];
                    double processedCItem = MyCos(double.Parse(nextCItem));
                    result.Append(Convert.ToString(processedCItem));

                    i += 3;
                    break;
                case "m":
                    double m1 = double.Parse(tokens[i + 2]);
                    double m2 = double.Parse(tokens[i + 3]);
                    result.Append(MyMax(m1, m2).ToString());

                    i += 4;
                    break;
                
                default:
                    result.Append(item);
                    break;
            }
        }

        return result;
    }
}