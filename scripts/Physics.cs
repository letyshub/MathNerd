using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace MathNerd;

public static class Physics
{
    public const float Gravity = 900f; // px/s²

    /// <summary>
    /// Moves <paramref name="pos"/> by velocity, applies gravity, then resolves
    /// AABB collisions against <paramref name="solids"/> (X and Y separately).
    /// </summary>
    public static void Update(
        ref Vector2 pos, ref Vector2 vel,
        float w, float h, float dt,
        IReadOnlyList<Rectangle> solids,
        out bool onGround)
    {
        vel.Y += Gravity * dt;
        onGround = false;

        // --- X ---
        pos.X += vel.X * dt;
        var b = R(pos, w, h);
        foreach (var s in solids)
        {
            if (!b.Intersects(s)) continue;
            var ov = Rectangle.Intersect(b, s);
            pos.X += vel.X > 0 ? -ov.Width : ov.Width;
            vel.X = 0;
            b = R(pos, w, h);
        }

        // --- Y ---
        pos.Y += vel.Y * dt;
        b = R(pos, w, h);
        foreach (var s in solids)
        {
            if (!b.Intersects(s)) continue;
            var ov = Rectangle.Intersect(b, s);
            if (vel.Y > 0) { pos.Y -= ov.Height; vel.Y = 0; onGround = true; }
            else           { pos.Y += ov.Height; vel.Y = 0; }
            b = R(pos, w, h);
        }
    }

    private static Rectangle R(Vector2 p, float w, float h) =>
        new((int)p.X, (int)p.Y, (int)w, (int)h);
}
