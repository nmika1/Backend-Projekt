public class TryCount
{
    private int count = 0;

    // Increments number of tries
    public void Increase()
    {
        count++;
    }

    // Returns total attempts
    public int GetCount()
    {
        return count;
    }
}

