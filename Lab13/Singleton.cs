namespace Lab13;

// SINGLETON: only one instance of the class exists, with a global access point.
public sealed class Logger
{
    // Lazy<T> gives thread-safe, lazy initialization
    private static readonly Lazy<Logger> _instance = new(() => new Logger());

    private readonly List<string> _messages = new();

    // Private constructor: nobody else can call 'new Logger()'
    private Logger() { Console.WriteLine("[Logger] Instance created."); }

    public static Logger Instance => _instance.Value;

    public void Log(string message)
    {
        string line = $"{DateTime.Now:HH:mm:ss} - {message}";
        _messages.Add(line);
        Console.WriteLine(line);
    }

    public int Count => _messages.Count;
}
