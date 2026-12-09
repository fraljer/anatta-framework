using Anatta.Framework.Graphics.Primitives;
using osuTK;
using System;
using System.Collections.Generic;
using System.Text;

namespace Anatta.Framework.Platform;

public interface IWindow : IHasBasicEvents {
    Vector2I ClientSize { get; }

    /// <summary>
    /// Maximum possible size for this <see cref="IWindow"/>.
    /// Only has effect when <see cref="AllowResizing"/> is <c>true</c>.
    /// </summary>
    Vector2I MaximumClientSize { get; }
    /// <summary>
    /// Minimum possible size for this <see cref="IWindow"/>.
    /// Only has effect when <see cref="AllowResizing"/> is <c>true</c>.
    /// </summary>
    Vector2I MinimumClientSize { get; }

    string Title { get; set; }

    /// <summary>
    /// Whether you can resize this see>Iwindow
    /// </summary>
    bool AllowResizing { get; set; }

    /// <summary>
    /// Position relative to the screen (0-1).
    /// </summary>
    Vector2 Position { get; set; }

    void Run();
}
