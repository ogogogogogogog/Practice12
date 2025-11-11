namespace Practice12;

public static class Settings
{
    private static readonly string _configPath;

    static Settings()
    {
        _configPath = "Practice12/bin/Debug/net8.0/Practice12.runtimeconfig.json";
    }

    public static void ShowPath()
    {
        Console.WriteLine($"Config path: {_configPath}");
    }
}
