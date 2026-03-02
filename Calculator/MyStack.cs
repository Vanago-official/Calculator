namespace Calculator;

public class SNode
{
    public string Data;
    public SNode? Past;

    public SNode(string data)
    {
        Data = data;
        Past = null;
    }
}

public class MyStack
{
    private SNode? top;

    public void Append(string data)
    {
        SNode newSNode = new SNode(data);

        newSNode.Past = top;
        top = newSNode;
    }

    public string Remove()
    {
        if (top == null)
        {
            throw new Exception("Can't remove from empty Stack");
        }

        string value = top.Data;
        top = top.Past;

        return value;
    }

    public bool IsEmpty()
    {
        return top == null;
    }

    public string Check()
    {
        return top != null ? top.Data : "-1";
    }
}