namespace Calculator;

public class QNode
{
    public string Data;
    public QNode? Next;

    public QNode(string data)
    {
        Data = data;
        Next = null;
    }
}

public class MyQueue
{
    private QNode? start;
    private QNode? end;

    public void Append(string data)
    {
        QNode newQNode = new QNode(data);

        if (end == null)
        {
            start = end = newQNode;
            return;
        }

        end.Next = newQNode;
        end = newQNode;
    }

    public string Remove()
    {
        if (start == null)
        {
            throw new Exception("Queue is empty. Can't remove");
        }

        string value = start.Data;
        start = start.Next;

        if (start == null)
        {
            end = null;
        }

        return value;
    }

    public bool IsEmpty()
    {
        return start == null;
    }
}