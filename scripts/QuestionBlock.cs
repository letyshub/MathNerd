using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MathNerd;

/// <summary>
/// Floating gold "?" block. Walk into it → math challenge.
/// Correct = green + 100 pts. Wrong = red + 3-second cooldown (no life loss).
/// </summary>
public class QuestionBlock
{
    public Vector2 Position;
    public const int Size = 50;
    public MathCategory Category;

    private enum State { Idle, Active, Solved, Failed }
    private State _state = State.Idle;
    private float _cooldown;

    public Rectangle Bounds =>
        new((int)Position.X, (int)Position.Y, Size, Size);

    public void Update(float dt, Player player)
    {
        if (_state == State.Solved) return;

        if (_cooldown > 0)
        {
            _cooldown -= dt;
            if (_cooldown <= 0) _state = State.Idle;
            return;
        }

        if (_state == State.Active) return;
        if (!player.IsAlive || player.IsFrozen) return;
        if (!player.Bounds.Intersects(Bounds)) return;

        _state = State.Active;
        player.Freeze();

        GameManager.ShowChallenge(
            Category,
            onSuccess: () =>
            {
                _state = State.Solved;
                player.Unfreeze();
                GameManager.AddScore(100);
            },
            onFail: () =>
            {
                _state = State.Failed;
                player.Unfreeze();
                _cooldown = 3f;
            }
        );
    }

    public void Draw(SpriteBatch sb, Texture2D pixel, SpriteFont font)
    {
        var (bg, label) = _state switch
        {
            State.Solved  => (new Color(80, 180, 80),   "OK"),
            State.Failed  => (new Color(180, 60, 60),   "X"),
            State.Active  => (new Color(230, 130, 0),   "!"),
            _             => (new Color(255, 210, 0),   "?"),
        };

        var r = Bounds;
        sb.Draw(pixel, r, bg);
        DrawBorder(sb, pixel, r, new Color(100, 70, 0), 3);

        var ts = font.MeasureString(label);
        sb.DrawString(font, label,
            new Vector2(r.X + Size / 2f - ts.X / 2f, r.Y + Size / 2f - ts.Y / 2f),
            Color.Black, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
    }

    private static void DrawBorder(SpriteBatch sb, Texture2D px, Rectangle r, Color c, int t)
    {
        sb.Draw(px, new Rectangle(r.X, r.Y, r.Width, t), c);
        sb.Draw(px, new Rectangle(r.X, r.Bottom - t, r.Width, t), c);
        sb.Draw(px, new Rectangle(r.X, r.Y, t, r.Height), c);
        sb.Draw(px, new Rectangle(r.Right - t, r.Y, t, r.Height), c);
    }
}
