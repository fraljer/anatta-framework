using OpenTK;
using SDL3;

namespace Anatta.Framework;

internal class SDLBindingsContext : IBindingsContext {
    public IntPtr GetProcAddress(string procName) {
        return SDL.GLGetProcAddress(procName);
    }
}