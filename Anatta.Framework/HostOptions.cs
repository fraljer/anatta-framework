using Anatta.Framework.Graphics.Primitives;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Anatta.Framework;

public class HostOptions {
    public string FriendlyGameName { get; set; } = string.Empty;
    public Vector2I WindowSize { get; set; } = new(1280, 720);
}
