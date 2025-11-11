namespace Practice12;

public class ObjectCounter
{
    private static int _count;

    public ObjectCounter()
    {
        _count++;
    }

    public static void ShowCount()
    {
        Console.WriteLine($"Объектов создано: {_count}");
    }
}
