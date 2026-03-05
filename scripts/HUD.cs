using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MathNerd;

public class HUD
{
    private readonly SpriteFont _font;
    private float _tauntTimer;
    private int _tauntIndex;
    private const float TauntInterval = 8f;

    private static readonly string[] Taunts =
    {
        "Keep going, you beautiful disaster.",
        "Math: 1  You: 0",
        "The nerd is suffering for your sins.",
        "Have you tried turning your brain off and on again?",
        "Your calculator believes in you. Barely.",
        "Disclaimer: No actual nerds were harmed. Yet.",
        "Fun fact: this is not fun.",
        "In an alternate universe, you got that right.",
        "The nerd's glasses are fogging up from stress.",
        "Error 418: I'm a teapot (and you're out of excuses).",
        "Aristotle did not die for this.",
        "Studies show: 100% of people who got this wrong were you.",
    };

    public HUD(SpriteFont font)
    {
        _font = font;
    }

    public void Update(float dt)
    {
        _tauntTimer += dt;
        if (_tauntTimer >= TauntInterval)
        {
            _tauntTimer = 0;
            _tauntIndex = (_tauntIndex + 1) % Taunts.Length;
        }
    }

    public void Draw(SpriteBatch sb, Texture2D pixel)
    {
        // Semi-transparent top bar
        sb.Draw(pixel, new Rectangle(0, 0, 1280, 58), new Color(0, 0, 0, 170));

        // Lives — pixel art hearts
        DrawText(sb, "Lives:", new Vector2(12, 8), Color.White, 0.88f);
        for (int i = 0; i < 3; i++)
        {
            Color hc = i < GameManager.Lives ? new Color(220, 40, 60) : new Color(55, 45, 55);
            DrawHeart(sb, pixel, 100 + i * 30, 8, hc);
        }

        // Score (right-aligned)
        string scoreStr = $"Score: {GameManager.Score}";
        float scoreW = _font.MeasureString(scoreStr).X * 0.88f;
        DrawText(sb, scoreStr, new Vector2(1268 - scoreW, 10), Color.White, 0.88f);

        // Taunt (centered, second row)
        var taunt = Taunts[_tauntIndex];
        var tw = _font.MeasureString(taunt).X * 0.62f;
        DrawText(sb, taunt, new Vector2(640 - tw / 2f, 32), new Color(210, 210, 80), 0.62f);
    }

    private void DrawText(SpriteBatch sb, string text, Vector2 pos, Color color, float scale)
    {
        sb.DrawString(_font, text, pos, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }

    // 20×18 pixel heart
    private static void DrawHeart(SpriteBatch sb, Texture2D pixel, int x, int y, Color c)
    {
        sb.Draw(pixel, new Rectangle(x + 2,  y,      6,  6), c); // left hump
        sb.Draw(pixel, new Rectangle(x + 12, y,      6,  6), c); // right hump
        sb.Draw(pixel, new Rectangle(x,      y + 3,  20, 7), c); // body
        sb.Draw(pixel, new Rectangle(x + 1,  y + 10, 18, 2), c);
        sb.Draw(pixel, new Rectangle(x + 3,  y + 12, 14, 2), c);
        sb.Draw(pixel, new Rectangle(x + 5,  y + 14, 10, 2), c);
        sb.Draw(pixel, new Rectangle(x + 7,  y + 16,  6, 1), c);
        sb.Draw(pixel, new Rectangle(x + 9,  y + 17,  2, 1), c);
    }
}
