using System.Diagnostics;

namespace Anatta.Framework.Timekeeping;

public static class Time {
    static readonly Stopwatch _clock = new();

    public static double Delta { get; internal set; }
    public static double Elapsed { get; internal set; }
    public static double Current => _clock.Elapsed.TotalSeconds;

    internal static void Start() {
        Delta = 0;
        Elapsed = 0;
        _clock.Restart();
    }

    internal static void Update(double delta) {
        Delta = delta;
        Elapsed += delta;
    }
}
