using System.Collections;

namespace Calculator;

public class LNode
{
    public string Data;
    public int? Index;
    public LNode? Next;

    public LNode(string data, int index)
    {
        Data = data;
        Index = index;
        Next = null;
    }
}

public class MyList : IEnumerable<string>
{
    private LNode? last;
    private LNode? first;
    private int count;

    public void Append(string data)
    {
        LNode newLNode = new LNode(data, count);

        if (first == null) first = last = newLNode;
        else
        {
            last!.Next = newLNode;
            last = newLNode;
        }

        count++;
    }

    public void Remove(string data)
    {
        string result = string.Empty;
        LNode? current = first;
        LNode? previous = null;


        while (current != null)
        {
            if (current.Data == data)
            {
                if (previous == null)
                {
                    first = current.Next;
                    if (first == null) last = null;
                }
                else
                {
                    previous.Next = current.Next;
                    if (current.Next == null) last = previous;
                }

                count--;
            }

            previous = current;
            current = current.Next;
            ReIndex();
        }
    }

    private void ReIndex()
    {
        int currentIndex = 0;
        LNode? current = first;

        while (current != null)
        {
            current.Index = currentIndex;
            currentIndex++;
            current = current.Next;
        }
    }


    public string this[int index]
    {
        get
        {
            if (index < 0 || index >= count || first == null)
            {
                throw new IndexOutOfRangeException();
            }

            LNode? current = first;
            while (current != null)
            {
                if (current.Index == index)
                {
                    return current.Data;
                }

                current = current.Next;
            }

            throw new IndexOutOfRangeException();
        }
        set
        {
            if (index < 0 || index >= count || first == null)
            {
                throw new IndexOutOfRangeException();
            }

            LNode? current = first;
            while (current != null)
            {
                if (current.Index == index)
                {
                    current.Data = value;
                    return;
                }

                current = current.Next;
            }

            throw new IndexOutOfRangeException();
        }
    }


    public IEnumerator<string> GetEnumerator()
    {
        LNode? current = first;
        while (current != null)
        {
            yield return current.Data;
            current = current.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}