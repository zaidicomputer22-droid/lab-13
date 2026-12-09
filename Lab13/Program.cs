using Lab13;

Console.WriteLine("===== Singleton Demo =====");
Logger a = Logger.Instance;
Logger b = Logger.Instance;
Console.WriteLine($"Same instance? {ReferenceEquals(a, b)}"); // True
a.Log("Message from a");
b.Log("Message from b");
Console.WriteLine($"Total messages (shared): {Logger.Instance.Count}");

Console.WriteLine();
Console.WriteLine("===== Facade Demo =====");
var theater = new HomeTheaterFacade();
theater.WatchMovie("Inception");
theater.EndMovie();

Console.WriteLine($"\nTotal log entries: {Logger.Instance.Count}");
