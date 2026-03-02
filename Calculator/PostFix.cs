namespace Calculator;

public class PostFix
{
    public static MyList Postfixing(MyList input)
    {
        MyList outputList = new();
        MyStack operatorsStack = new();
        HashSet<string> leftAsociation = new HashSet<string> { "+", "-", "*", "/" };
        Dictionary<string, int> operators = new Dictionary<string, int>
        {
            { "^", 3 },
            { "*", 2 },
            { "/", 2 },
            { "+", 1 },
            { "-", 1 },
            { "(", 0 }
        };

        foreach (var item in input)
        {
            bool isNumber = double.TryParse(item, out double _);
            if (isNumber)
            {
                outputList.Append(item);
                continue;
            }

            if (item == "(")
            {
                operatorsStack.Append(item);
                continue;
            }

            if (item == ")")
            {
                while (operatorsStack.Check() != "(")
                {
                    outputList.Append(operatorsStack.Remove());
                }

                if (!operatorsStack.IsEmpty())
                {
                    operatorsStack.Remove();
                }
            }

            if (leftAsociation.Contains(item) || item == "^")
            {
                if (operatorsStack.IsEmpty())
                {
                    operatorsStack.Append(item);
                    continue;
                }

                while (!operatorsStack.IsEmpty() && operatorsStack.Check() != "(")
                {
                    var top = operatorsStack.Check();


                    if (operators[top] > operators[item] ||
                           operators[top] == operators[item] && leftAsociation.Contains(item))
                    {
                        outputList.Append(operatorsStack.Remove());
                    }
                    else
                    {
                        break;
                    }
                    
                }
                operatorsStack.Append(item);
            }
        }

        while (!operatorsStack.IsEmpty())
        {
            outputList.Append(operatorsStack.Remove());
        }
        return outputList;
    }
}