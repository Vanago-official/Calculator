namespace Calculator;

public class Tokenizers
{
    public static MyList Tokenize(string input)
    {
        MyList tokens = new();

        input = input.Replace(" ", "").ToLower()
            .Replace("max", "m")
            .Replace("sin", "s")
            .Replace("cos", "c");


        for (int i = 0; i < input.Length;)
        {
            char item = input[i];

            if (char.IsDigit(item))
            {
                string numbers = "";
                while ((i < input.Length && char.IsDigit(input[i])) || (i < input.Length && input[i] == '.'))
                {
                    numbers += input[i];
                    i++;
                }

                tokens.Append(numbers);
            }
            else
            {
                tokens.Append(item.ToString());
                i++;
            }
        }

        tokens.Remove(",");
        tokens = AditionalFunction.Converter(tokens);
        return tokens;
    }
}