

using Anatta.Framework.Platform;
using Anatta.Framework.Platform.OsuTK;

namespace Anatta.Framework;

public class Game : IDisposable {
    IWindow _window;

    public Game(string gameName, HostOptions? options = null) {
        _window = new OsuTKWindow(gameName, options);
    }

    protected internal virtual void Update() {
    }

    protected internal virtual void Draw() {
    }

    protected internal virtual void Load() {
    }

    public void Run() {
        Timekeeping.Time.Start();
        _window.HookEvents(this);
        _window.Run();
    }

    #region IDisposable impl.
    private bool _isDisposed;

    protected virtual void Dispose(bool disposing) {
        if (!_isDisposed) {
            if (!disposing) return;

            _window.Dispose();

            _isDisposed = true;
        }
    }

    public void Dispose() {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
    #endregion
}
