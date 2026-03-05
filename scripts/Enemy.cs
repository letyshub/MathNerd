using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MathNerd;

public class Enemy
{
    public Vector2 Position;
    public Vector2 Velocity;
    public const int W = 34, H = 40;
    public bool OnGround;
    public bool IsAlive = true;
    public bool IsChallenging;

    public MathCategory Category;
    public string Name = "??";

    private float _dir = 1f;
    private const float Speed = 72f;

    public Rectangle Bounds =>
        new((int)Position.X, (int)Position.Y, W, H);

    public void Update(float dt, IReadOnlyList<Rectangle> platforms)
    {
        if (!IsAlive || IsChallenging) return;

        Velocity.X = _dir * Speed;
        Physics.Update(ref Position, ref Velocity, W, H, dt, platforms, out OnGround);

        // Reverse at level edges
        if (Position.X <= 0 || Position.X >= 3200 - W) _dir *= -1f;
    }

    public void OnStomped(Player player)
    {
        if (IsChallenging || !IsAlive) return;
        IsChallenging = true;
        player.Freeze();

        GameManager.ShowChallenge(
            Category,
            onSuccess: () =>
            {
                IsAlive = false;
                player.Unfreeze();
                GameManager.AddScore(200);
            },
            onFail: () =>
            {
                IsChallenging = false;
                player.Unfreeze();
                GameManager.LoseLife();
                // Knock the player away
                var away = player.Position - Position;
                if (away.LengthSquared() > 0) away.Normalize();
                player.Velocity = away * 380f + new Vector2(0, -200f);
            }
        );
    }

    public void Draw(SpriteBatch sb, Texture2D pixel, SpriteFont font)
    {
        if (!IsAlive) return;
        var r = Bounds;

        // Colors — cool bully palette
        var skin    = new Color(245, 196, 145);
        var skinD   = new Color(210, 150, 105);
        var capRed  = new Color(200, 30,  30);   // snapback crown
        var capDark = new Color(140, 15,  15);   // cap brim & shadow
        var sunglass= new Color(15,  15,  15);   // frame + lens
        var shine   = new Color(200, 230, 255);  // lens shine
        var jacket  = new Color(28,  28,  28);   // leather jacket
        var lapel   = new Color(55,  55,  55);   // gray lapels
        var zipper  = new Color(190, 190, 190);  // silver zipper
        var jeans   = new Color(60,  100, 180);  // blue jeans
        var jeansL  = new Color(100, 140, 220);  // torn highlights
        var shoe    = new Color(80,  50,  20);   // dark brown shoes
        var shoeH   = new Color(120, 80,  35);   // shoe toe highlight
        var mus     = new Color(50,  25,  5);    // moustache

        int bx = r.X, by = r.Y;
        void D(int dx, int dy, int w, int h, Color c) =>
            sb.Draw(pixel, new Rectangle(bx + dx, by + dy, w, h), c);

        // ── SNAPBACK CAP (backwards — brim sticks out LEFT) ───────────────
        D( 2, -7, 30,  7, capRed);              // crown
        D(-5, -3,  8,  4, capDark);             // brim sticking left
        D( 2, -7,  3,  2, capDark);             // back shadow
        D(14, -9,  4,  2, capDark);             // button on top

        // ── FACE ──────────────────────────────────────────────────────────
        D( 3,  0, 28, 16, skin);                // face
        D( 1,  4,  2,  6, skinD);              // left ear
        D(31,  4,  2,  6, skinD);              // right ear

        // ── SUNGLASSES (big, black, oversized) ────────────────────────────
        D( 2,  4, 14,  8, sunglass);            // left lens frame
        D(18,  4, 14,  8, sunglass);            // right lens frame
        D( 3,  5, 12,  6, sunglass);            // left lens fill
        D(19,  5, 12,  6, sunglass);            // right lens fill
        D( 4,  5,  3,  2, shine);               // left shine
        D(20,  5,  3,  2, shine);               // right shine
        D(16,  6,  2,  4, sunglass);            // bridge

        // ── NOSE & MOUSTACHE ──────────────────────────────────────────────
        D(14, 11,  6,  2, skinD);               // nose
        D( 8, 13, 18,  2, mus);                 // moustache bar
        D( 7, 14,  4,  1, mus);                 // left curl
        D(23, 14,  4,  1, mus);                 // right curl

        // ── NECK ──────────────────────────────────────────────────────────
        D(13, 16,  8,  3, skin);

        // ── LEATHER JACKET ────────────────────────────────────────────────
        D( 0, 19, 34, 13, jacket);              // jacket body
        D( 0, 19,  7, 13, lapel);               // left lapel
        D(27, 19,  7, 13, lapel);               // right lapel
        D(15, 19,  4, 13, zipper);              // zipper line (thin)
        D( 1, 26,  3,  4, new Color(40, 40, 40)); // left jacket shine
        D(30, 26,  3,  4, new Color(40, 40, 40)); // right jacket shine

        // ── JEANS ─────────────────────────────────────────────────────────
        D( 2, 31, 14,  9, jeans);               // left leg
        D(18, 31, 14,  9, jeans);               // right leg
        D( 4, 32,  3,  5, jeansL);              // left tear highlight
        D(20, 32,  3,  5, jeansL);              // right tear highlight
        D( 7, 35,  5,  3, jeansL);              // left tear 2
        D(22, 35,  5,  3, jeansL);              // right tear 2

        // ── SHOES ─────────────────────────────────────────────────────────
        D(-1, 37, 18,  5, shoe);                // left shoe (extends forward)
        D(17, 37, 18,  5, shoe);                // right shoe
        D(-1, 37,  4,  2, shoeH);              // left toe highlight
        D(30, 37,  4,  2, shoeH);              // right toe highlight

        // ── NAME TAG ──────────────────────────────────────────────────────
        var nameSize = font.MeasureString(Name) * 0.55f;
        sb.DrawString(font, Name,
            new Vector2(r.X + W / 2f - nameSize.X / 2f, r.Y - 18),
            Color.Yellow, 0f, Vector2.Zero, 0.55f, SpriteEffects.None, 0f);
    }
}
