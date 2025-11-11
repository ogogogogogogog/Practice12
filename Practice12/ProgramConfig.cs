namespace Practice12;

public static class ProgramConfig
{
    public const string Version = "1.0";
    public const string Developer = "Unknown";

    public static void ShowInfo()
    {
        Console.WriteLine($"Version: {Version}, Developer: {Developer}");
    }
}
