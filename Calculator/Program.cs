namespace Calculator;

class Program
{
    static void Main(string[] args)
    {

        // var expression = "125 +9 3+5^2 + s in ( 45 ) + 1+ c o  s( 45) + max( 1 , 4)   - 2  1 *2+5*(   2   1   )"; // вираз
        //
        // var res = Tokenizers.Tokenize(expression); // токенізувати
        //
        // foreach (var VARIABLE in res) // вивести результат токенізації
        // {
        //     Console.Write(VARIABLE);
        //     Console.Write(" ");
        // }
        //
        // Console.WriteLine("");
        // Console.WriteLine("-----------------------------");
        //
        // res = PostFix.Postfixing(res); // перевести в постфіксний тип
        //
        // foreach (var VARIABLE in res) // вивести результат постфіксу
        // {
        //     Console.Write(VARIABLE);
        //     Console.Write(" ");
        // }
        //
        // Console.WriteLine("");
        // Console.WriteLine("-----------------------------");
        //
        // double result = Calculator.Calculate(res);
        //
        // Console.Write("Result: ");
        // Console.WriteLine(result);
        //
        // Console.WriteLine("-----------------------------");
        //
        // Console.WriteLine($"Max function: {AditionalFunction.MyMax(2, 1)}");
        //
        // int test = 360;
        //
        // Console.WriteLine($"MySin >>> {AditionalFunction.MySin(test)}");
        // Console.WriteLine($"Sin >>> {Math.Sin(test)}");
        //
        // Console.WriteLine($"MyCos >>> {AditionalFunction.MyCos(test)}");
        // Console.WriteLine($"Cos >>> {Math.Cos(test)}");

        while (true)
        {
            Console.Write("Enter your expression (press enter to exit): ");
            string uInput = Console.ReadLine();
            try
            {
                Console.WriteLine(Calculator.Calculate(PostFix.Postfixing(Tokenizers.Tokenize(uInput))));

            }
            catch (Exception)
            {
                break;
            }
        }
    }
}