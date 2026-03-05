using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MathNerd;

public class Player
{
    public Vector2 Position;
    public Vector2 Velocity;
    public const int W = 32, H = 48;
    public bool OnGround;
    public bool IsFrozen;
    public bool IsAlive = true;

    public event Action? Died;

    private KeyboardState _prevKeys;
    private const float Speed      = 230f;
    private const float JumpVel    = -600f;
    private const int   LevelW     = 3200;

    // Coyote time: allow jump for a short window after leaving a platform edge
    private float _coyoteTimer;
    private const float CoyoteDuration = 0.10f;

    // Jump buffer: remember a jump press for a short window before landing
    private float _jumpBufferTimer;
    private const float JumpBufferDuration = 0.12f;

    public Rectangle Bounds =>
        new((int)Position.X, (int)Position.Y, W, H);

    // Thin strip at the very bottom — used for stomp detection
    private Rectangle FeetBounds =>
        new((int)Position.X + 4, (int)(Position.Y + H - 6), W - 8, 10);

    public void Update(float dt, KeyboardState keys,
        IReadOnlyList<Rectangle> platforms, List<Enemy> enemies)
    {
        if (!IsAlive || IsFrozen) { _prevKeys = keys; return; }

        float dx = 0;
        if (keys.IsKeyDown(Keys.A) || keys.IsKeyDown(Keys.Left))  dx -= 1;
        if (keys.IsKeyDown(Keys.D) || keys.IsKeyDown(Keys.Right)) dx += 1;
        Velocity.X = dx * Speed;

        bool jumpJust =
            (keys.IsKeyDown(Keys.W) || keys.IsKeyDown(Keys.Space) || keys.IsKeyDown(Keys.Up)) &&
            !(_prevKeys.IsKeyDown(Keys.W) || _prevKeys.IsKeyDown(Keys.Space) || _prevKeys.IsKeyDown(Keys.Up));

        // Feed the jump buffer on fresh press
        if (jumpJust) _jumpBufferTimer = JumpBufferDuration;
        else          _jumpBufferTimer = Math.Max(0, _jumpBufferTimer - dt);

        // Maintain coyote time while on ground; drain it once airborne
        if (OnGround) _coyoteTimer = CoyoteDuration;
        else          _coyoteTimer = Math.Max(0, _coyoteTimer - dt);

        // Execute jump if buffer is active AND coyote window is open
        if (_jumpBufferTimer > 0 && _coyoteTimer > 0)
        {
            Velocity.Y      = JumpVel;
            _jumpBufferTimer = 0;
            _coyoteTimer     = 0;
        }

        float prevVelY = Velocity.Y;
        Physics.Update(ref Position, ref Velocity, W, H, dt, platforms, out OnGround);

        Position.X = Math.Clamp(Position.X, 0, LevelW - W);
        if (Position.Y > 820) Die(); // fell into the void

        // Enemy collision
        foreach (var e in enemies)
        {
            if (!e.IsAlive || e.IsChallenging) continue;
            if (!Bounds.Intersects(e.Bounds)) continue;

            if (prevVelY > 80f && FeetBounds.Intersects(e.Bounds))
            {
                e.OnStomped(this);
                Velocity.Y = JumpVel * 0.35f; // stomp bounce
            }
            else
            {
                Die();
            }
            break;
        }

        _prevKeys = keys;
    }

    public void Freeze()   { IsFrozen = true; Velocity = Vector2.Zero; }
    public void Unfreeze() { IsFrozen = false; }

    public void Die()
    {
        if (!IsAlive) return;
        IsAlive = false;
        Died?.Invoke();
    }

    public void Draw(SpriteBatch sb, Texture2D pixel, SpriteFont font)
    {
        if (!IsAlive) return;
        var r = Bounds;

        // Palette — nerd-Mario pixel art
        var skin  = new Color(245, 196, 145);
        var skinD = new Color(210, 150, 105);
        var hair  = new Color(112, 60, 18);
        var hairH = new Color(150, 90, 36);    // highlight/flip
        var frm   = new Color(22, 12, 4);       // glasses frame
        var lens  = new Color(115, 188, 242);   // blue lens
        var pup   = new Color(15, 15, 40);      // pupil
        var wht   = new Color(248, 248, 248);   // shirt / gloves
        var ovr   = new Color(44, 88, 196);     // overalls blue
        var ovrD  = new Color(28, 60, 148);     // overalls pocket shade
        var gld   = new Color(235, 182, 22);    // suspender buttons
        var shoe  = new Color(95, 55, 18);      // brown shoes
        var red   = new Color(212, 28, 28);     // bow tie
        var redD  = new Color(148, 14, 14);     // bow tie knot
        var mus   = new Color(68, 32, 6);       // moustache
        var chk   = new Color(232, 158, 138);   // rosy cheeks
        var sockW = Color.White;
        var sockB = new Color(44, 88, 196);

        int bx = r.X, by = r.Y;
        // Local helper: draw offset rectangle
        void D(int dx, int dy, int w, int h, Color c) =>
            sb.Draw(pixel, new Rectangle(bx + dx, by + dy, w, h), c);

        // ── HAIR ──────────────────────────────────────────────
        D( 3,  0, 26,  6, hair);             // top band
        D( 3,  4,  3,  9, hair);             // left side lock
        D(26,  4,  3,  9, hair);             // right side lock
        D(22,  1,  8,  3, hairH);            // side-combed highlight

        // ── FACE ──────────────────────────────────────────────
        D( 5,  4, 22, 18, skin);             // main face
        D( 3,  8,  2,  6, skinD);            // left ear
        D(27,  8,  2,  6, skinD);            // right ear

        // ── GLASSES ───────────────────────────────────────────
        D( 3, 12, 12,  9, frm);              // left frame
        D(17, 12, 12,  9, frm);              // right frame
        D( 4, 13, 10,  7, lens);             // left lens
        D(18, 13, 10,  7, lens);             // right lens
        D( 6, 15,  4,  3, pup);              // left pupil
        D(21, 15,  4,  3, pup);              // right pupil
        D(15, 14,  2,  3, frm);              // bridge

        // ── CHEEKS & NOSE ─────────────────────────────────────
        D( 5, 18,  3,  2, chk);              // left cheek
        D(24, 18,  3,  2, chk);              // right cheek
        D(14, 20,  4,  2, skinD);            // nose

        // ── MOUSTACHE ─────────────────────────────────────────
        D( 9, 21, 14,  3, mus);
        D( 8, 23,  4,  1, mus);              // left curl
        D(20, 23,  4,  1, mus);              // right curl

        // ── NECK ──────────────────────────────────────────────
        D(13, 22,  6,  4, skin);

        // ── SHIRT (white body, drawn before overalls) ─────────
        D( 2, 26, 28, 14, wht);

        // ── GLOVES (puffy, stick out on sides) ────────────────
        D(-5, 32,  9,  9, wht);              // left glove
        D(28, 32,  9,  9, wht);              // right glove
        D(-5, 36,  3,  2, new Color(200, 200, 200)); // finger crease left
        D(34, 36,  3,  2, new Color(200, 200, 200)); // finger crease right

        // ── SUSPENDER STRAPS ──────────────────────────────────
        D( 7, 26,  4, 13, ovr);              // left strap
        D(21, 26,  4, 13, ovr);              // right strap
        D( 8, 26,  3,  3, gld);              // left button
        D(21, 26,  3,  3, gld);              // right button

        // ── OVERALL BIB ───────────────────────────────────────
        D( 8, 28, 16, 10, ovr);
        D(11, 31,  9,  5, ovrD);             // bib pocket

        // ── BOW TIE (over shirt/neck) ─────────────────────────
        D( 6, 23,  7,  5, red);              // left wing
        D(19, 23,  7,  5, red);              // right wing
        D(13, 24,  6,  3, redD);             // center knot

        // ── WAISTBAND & LEGS ──────────────────────────────────
        D( 2, 37, 28,  4, ovr);              // waistband
        D( 2, 40, 13,  8, ovr);              // left leg
        D(17, 40, 13,  8, ovr);              // right leg

        // ── SOCKS (white + blue stripes) ──────────────────────
        D( 3, 43, 11,  2, sockW);
        D( 3, 45, 11,  2, sockB);
        D(18, 43, 11,  2, sockW);
        D(18, 45, 11,  2, sockB);

        // ── SHOES (brown, wider than legs) ────────────────────
        D(-1, 45, 16,  5, shoe);             // left (extends forward)
        D(17, 45, 16,  5, shoe);             // right
        D(-1, 45,  5,  2, new Color(125, 75, 30)); // left toe highlight
        D(28, 45,  5,  2, new Color(125, 75, 30)); // right toe highlight
    }
}
