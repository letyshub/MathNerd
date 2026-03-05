using Microsoft.Xna.Framework;

namespace MathNerd;

public class Camera
{
    public float X { get; private set; }

    private const int LevelWidth = 3200;
    private const int ViewWidth  = 1280;

    public void Follow(float targetX)
    {
        X = Math.Clamp(targetX - ViewWidth / 2f, 0, LevelWidth - ViewWidth);
    }

    // Integer translation avoids sub-pixel shimmer
    public Matrix Transform => Matrix.CreateTranslation(-(int)X, 0, 0);
}
