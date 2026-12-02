public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        // changed the else statement to else if (value < Data) so
        // a value that is equal to Data is not inserted

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }

        else if (value > Data)
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        // search for a value in the tree - if found return true
        bool found;

        if (value == Data)
        {
            found = true;
        }

        else if (value < Data)
        {
            if (Left is not null)
            {
                found = Left.Contains(value);
            }
            else
            {
                found = false;
            }
        }

        else
        {
            if (Right is not null)
            {
                found = Right.Contains(value);
            }
            else
            {
                found = false;
            }
        }

        return found;
    }

    public int GetHeight()
    {
        int height = 1;

        if (Left is not null || Right is not null)
        {
            var leftHeight = Left?.GetHeight() ?? 0;
            var rightHeight = Right?.GetHeight() ?? 0;
            height += Math.Max(leftHeight, rightHeight);
        }

        return height;
    }
}