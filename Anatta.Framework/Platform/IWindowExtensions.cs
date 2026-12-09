namespace Anatta.Framework.Platform;

public static class IWindowExtensions {

    /// <summary>
    /// Hooks events for the supported window implementation.
    /// </summary>
    /// <param name="window">The window for which to hook events.</param>
    /// <param name="game">The game associated with the window.</param>
    internal static void HookEvents(this IWindow window, Game game) {
        switch (window) {
            case OsuTK.OsuTKWindow osuTKWindow:
                osuTKWindow.Initialised += (s, e) => game.Load();
                osuTKWindow.Drawn += (s, e) => game.Draw();
                osuTKWindow.Updated += (s, e) => { 
                    Timekeeping.Time.Update(e.Time);
                    game.Update(); 
                };
                break;
        }
    }
}
