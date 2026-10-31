using OpenTK.Mathematics;

namespace Anatta.Framework.Windowing;

/// <summary>
/// Options that a <see cref="Game"/> can use.
/// </summary>
public class GameOptions {
    public Vector2i WindowSize;
    public string? GameTitle;

    public GameOptions(Vector2i? windowSize = null, string? gameTitle = null) {
        WindowSize = windowSize ?? new Vector2i(1024, 720);
        this.GameTitle = gameTitle ?? null!;
    }
}
