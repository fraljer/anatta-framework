using osuTK;
using System;
using System.Collections.Generic;
using System.Text;

namespace Anatta.Framework.Platform;

public interface IHasBasicEvents : IDisposable {
    event EventHandler? Initialised;
    event EventHandler<FrameEventArgs>? Drawn;
    event EventHandler<FrameEventArgs>? Updated;
}
