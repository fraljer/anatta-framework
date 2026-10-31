using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using _Colour = SixLabors.ImageSharp.Color;

namespace Anatta.Framework.Graphics.Renderers;

public static class NativeTextRenderer {
    public static Texture CreateString(
        FontFace font,
        string text,
        float size,
        ColourInfo colour,
        int padding = 4) {

        var data = font.Bytes;
        FontCollection x = new();
        FontFamily y = x.Add(new MemoryStream(data));
        Font z = y.CreateFont(size);

        RichTextOptions w = new(z) {
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top
        };

        FontRectangle xx = TextMeasurer.MeasureBounds(text, w);

        int width = (int)MathF.Ceiling(xx.Width) + padding * 2 * 2;
        int height = (int)MathF.Ceiling(xx.Height) + padding * 2 * 2;

        w.Origin = new PointF(padding - xx.X, padding - xx.Y);

        using Image<Rgba32> yy = new(width, height);
        yy.Mutate(ctx => ctx.Paint(canvas =>
             canvas.DrawText(w, text, Brushes.Solid(
                 _Colour.FromPixel(new Rgba32(colour.Top.R, colour.Top.G, colour.Top.B, 255))), pen: null)));

        byte[] zz = new byte[width * height * 4];
        yy.CopyPixelDataTo(zz);

        return Texture.FromRawBytes(zz, width, height);
    }
}
