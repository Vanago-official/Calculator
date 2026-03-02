namespace Calculator;

public class Calculator
{
    public static double Power(double x, double y)
    {
        double result = 1;
        for (int i = 0; i < y; i++)
        {
            result *= x;
        }
        return result;
    }
    public static double Calculate(MyList expression)
    {
        MyStack numbers = new();

        foreach (var item in expression)
        {
            bool isNumber = double.TryParse(item, out double _);
            if (isNumber)
            {
                numbers.Append(item);
            }

            else
            {
                if (item == "^")
                {
                    double o1 = Convert.ToDouble(numbers.Remove());
                    double o2 = Convert.ToDouble(numbers.Remove());
                    o2 = Power(o2, o1);
                    numbers.Append(Convert.ToString(o2));
                }
                else
                {
                    double o1 = double.Parse(numbers.Remove());
                    double o2 = double.Parse(numbers.Remove());
                    double result = item switch
                    {
                        "+" => o2 + o1,
                        "-" => o2 - o1,
                        "*" => o2 * o1,
                        "/" => o2 / o1,
                        _ => throw new Exception($"Unknown operator >>> {item}")
                    };
                    numbers.Append(Convert.ToString((result)));
                }
            }
        }

        return double.Parse(numbers.Remove());
    }
}