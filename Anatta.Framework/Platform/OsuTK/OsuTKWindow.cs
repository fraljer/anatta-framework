using Anatta.Framework.Graphics.Primitives;
using osuTK;

namespace Anatta.Framework.Platform.OsuTK;

internal class OsuTKWindow : GameWindow, IWindow {
    Vector2I minimumClientSize;
    Vector2I maximumClientSize;

    #region IWindow impl.
    Vector2I IWindow.ClientSize => new(ClientSize.Width, ClientSize.Height);

    Vector2I IWindow.MinimumClientSize => minimumClientSize;
    Vector2I IWindow.MaximumClientSize => maximumClientSize;

    string IWindow.Title {
        get => Title;
        set => Title = value;
    }

    bool IWindow.AllowResizing {
        get => WindowBorder == WindowBorder.Resizable;
        set => WindowBorder = value ? WindowBorder.Resizable : WindowBorder.Fixed;
    }

    Vector2 IWindow.Position {
        get {
            var display = DisplayDevice.Default;
            return new Vector2((float)Location.X / display.Width, (float)Location.Y / display.Height);
        }
        set {
            var display = DisplayDevice.Default;
            Location = new System.Drawing.Point(
                (int)MathF.Round(value.X * display.Width),
                (int)MathF.Round(value.Y * display.Height));
        }
    }

    void IWindow.Run() => Run();
    #endregion

    public OsuTKWindow(string gameName, HostOptions? options = null) {
        options ??= new HostOptions();

        Title = string.IsNullOrWhiteSpace(options.FriendlyGameName)
            ? $"Anatta.Framework running {gameName}"
            : options.FriendlyGameName;

        ClientSize = new System.Drawing.Size(
            Math.Max(1, options.WindowSize.X),
            Math.Max(1, options.WindowSize.Y));
    }

    #region events
    public event EventHandler? Initialised;
    public event EventHandler<FrameEventArgs>? Drawn;
    public event EventHandler<FrameEventArgs>? Updated;

    protected override void OnLoad(EventArgs e) {
        base.OnLoad(e);
        Initialised?.Invoke(this, e);
    }

    protected override void OnRenderFrame(FrameEventArgs e) {
        base.OnRenderFrame(e);
        Drawn?.Invoke(this, e);
    }

    protected override void OnUpdateFrame(FrameEventArgs e) {
        base.OnUpdateFrame(e);
        Updated?.Invoke(this, e);
    }
    #endregion

    protected override void Dispose(bool manual) {
        if (manual) {
            Initialised = null;
            Drawn = null;
            Updated = null;
        }
        base.Dispose(manual);
    }
}
