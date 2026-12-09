using Anatta.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace notunittest;

// this sounds really really bad
internal class NUTGame : Game {
    public NUTGame() : base("NUTGame", new HostOptions { FriendlyGameName = "NUTGame" }) { }

    protected override void Load() { }
    protected override void Update() { }
    protected override void Draw() { }
}
