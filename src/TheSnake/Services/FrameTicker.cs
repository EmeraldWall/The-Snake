namespace TheSnake.Services;

/// <summary>Calls back once per screen frame while running.</summary>
public interface IFrameTicker
{
    bool IsRunning { get; }

    /// <summary>Starts calling <paramref name="onFrame"/> with the frame time in milliseconds.</summary>
    void Start(Action<double> onFrame);

    void Stop();
}
