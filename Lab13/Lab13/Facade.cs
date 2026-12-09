namespace Lab13;

// ---- Complex subsystem classes ----
public class Amplifier
{
    public void On() => Logger.Instance.Log("Amplifier on");
    public void SetVolume(int level) => Logger.Instance.Log($"Amplifier volume set to {level}");
    public void Off() => Logger.Instance.Log("Amplifier off");
}

public class DvdPlayer
{
    public void On() => Logger.Instance.Log("DVD player on");
    public void Play(string movie) => Logger.Instance.Log($"Playing \"{movie}\"");
    public void Off() => Logger.Instance.Log("DVD player off");
}

public class Projector
{
    public void On() => Logger.Instance.Log("Projector on");
    public void WideScreenMode() => Logger.Instance.Log("Projector in widescreen mode");
    public void Off() => Logger.Instance.Log("Projector off");
}

public class Lights
{
    public void Dim(int level) => Logger.Instance.Log($"Lights dimmed to {level}%");
    public void On() => Logger.Instance.Log("Lights on");
}

// ---- FACADE: one simple interface over the subsystem ----
public class HomeTheaterFacade
{
    private readonly Amplifier _amp = new();
    private readonly DvdPlayer _dvd = new();
    private readonly Projector _projector = new();
    private readonly Lights _lights = new();

    public void WatchMovie(string movie)
    {
        Logger.Instance.Log("--- Get ready to watch a movie ---");
        _lights.Dim(10);
        _projector.On();
        _projector.WideScreenMode();
        _amp.On();
        _amp.SetVolume(5);
        _dvd.On();
        _dvd.Play(movie);
    }

    public void EndMovie()
    {
        Logger.Instance.Log("--- Shutting movie theater down ---");
        _dvd.Off();
        _amp.Off();
        _projector.Off();
        _lights.On();
    }
}
