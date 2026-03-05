using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MathNerd;

public class Level
{
    public Camera Camera { get; } = new();

    private readonly List<Rectangle> _platforms = new();

    private readonly List<Enemy> _enemies = new();
    private readonly List<QuestionBlock> _blocks = new();

    private readonly Player _player;
    private readonly Texture2D _pixel;
    private readonly SpriteFont _font;

    private float _respawnTimer = -1f;

    public event Action? RespawnRequested;

public Level(Texture2D pixel, SpriteFont font)
    {
        _pixel = pixel;
        _font  = font;

        BuildPlatforms();
        BuildBlocks();
        BuildEnemies();

        _player = new Player { Position = new Vector2(80, 600) };
        _player.Died += OnPlayerDied;
    }

    // -------------------------------------------------------------------------
    // Layout
    // -------------------------------------------------------------------------

    private void BuildPlatforms()
    {
        _platforms.Add(new Rectangle(0,    660, 3200, 80));  // ground
        _platforms.Add(new Rectangle(220,  520,  300, 22));
        _platforms.Add(new Rectangle(620,  400,  300, 22));
        _platforms.Add(new Rectangle(1020, 300,  300, 22));
        _platforms.Add(new Rectangle(1420, 480,  300, 22));
        _platforms.Add(new Rectangle(1820, 360,  300, 22));
        _platforms.Add(new Rectangle(2220, 260,  400, 22));
        _platforms.Add(new Rectangle(2700, 400,  300, 22));
        _platforms.Add(new Rectangle(2900, 260,  200, 22));
    }

    private void BuildBlocks()
    {
        Block(370,  430, MathCategory.Easy);
        Block(770,  310, MathCategory.Negative);
        Block(1150, 210, MathCategory.Fractions);
        Block(1570, 390, MathCategory.Powers);
        Block(1980, 270, MathCategory.Algebra);
        Block(2380, 170, MathCategory.Easy);
        Block(2790, 310, MathCategory.Algebra);
    }

    private void Block(int x, int y, MathCategory cat) =>
        _blocks.Add(new QuestionBlock { Position = new Vector2(x, y), Category = cat });

    private void BuildEnemies()
    {
        Mob(460,  620, MathCategory.Easy,      "Bully McNumber");
        Mob(820,  360, MathCategory.Negative,  "Negative Nancy");
        Mob(1260, 620, MathCategory.Fractions, "Fraction Fiona");
        Mob(1620, 440, MathCategory.Powers,    "Power Pete");
        Mob(2120, 620, MathCategory.Algebra,   "Al G. Bra");
        Mob(2650, 620, MathCategory.Negative,  "Minus Mike");
        Mob(3000, 620, MathCategory.Algebra,   "Prof. X (solved)");
    }

    private void Mob(int x, int y, MathCategory cat, string name) =>
        _enemies.Add(new Enemy { Position = new Vector2(x, y), Category = cat, Name = name });

    // -------------------------------------------------------------------------
    // Update
    // -------------------------------------------------------------------------

    public void Update(float dt, KeyboardState keys)
    {
        if (_respawnTimer > 0)
        {
            _respawnTimer -= dt;
            if (_respawnTimer <= 0) RespawnRequested?.Invoke();
            return;
        }

        _player.Update(dt, keys, _platforms, _enemies);

        foreach (var e in _enemies)
            e.Update(dt, _platforms);

        foreach (var b in _blocks)
            b.Update(dt, _player);

        Camera.Follow(_player.Position.X + Player.W / 2f);
    }

    // -------------------------------------------------------------------------
    // Draw (world space — camera matrix applied by caller)
    // -------------------------------------------------------------------------

    public void DrawWorld(SpriteBatch sb, Texture2D pixel, SpriteFont font)
    {
        // Decorative background hills
        DrawHills(sb, pixel);

        // Platforms
        foreach (var r in _platforms)
        {
            if (r.Height >= 60) DrawPavement(sb, pixel, r);
            else                DrawBricks(sb, pixel, r);
        }

        // Question blocks
        foreach (var b in _blocks) b.Draw(sb, pixel, font);

        // Enemies
        foreach (var e in _enemies) e.Draw(sb, pixel, font);

        // Player
        _player.Draw(sb, pixel, font);
    }

    private static void DrawBricks(SpriteBatch sb, Texture2D pixel, Rectangle r)
    {
        var brick  = new Color(178, 88, 32);
        var mortar = new Color(95,  50, 16);
        var bright = new Color(220, 130, 65);

        sb.Draw(pixel, r, brick);
        sb.Draw(pixel, new Rectangle(r.X, r.Y, r.Width, 2), bright); // top edge

        int half   = r.Height / 2;
        int brickW = 16;

        // Horizontal mortar
        sb.Draw(pixel, new Rectangle(r.X, r.Y + half, r.Width, 2), mortar);

        // Vertical mortar — staggered per row
        for (int row = 0; row < 2; row++)
        {
            int oy = r.Y + row * half;
            int offset = row == 0 ? 0 : brickW / 2;
            for (int x = r.X + offset; x < r.X + r.Width; x += brickW)
                sb.Draw(pixel, new Rectangle(x, oy, 2, half), mortar);
        }
    }

    private static void DrawPavement(SpriteBatch sb, Texture2D pixel, Rectangle r)
    {
        var grass   = new Color(55,  160, 55);
        var grassD  = new Color(35,  115, 35);
        var stone   = new Color(118, 112, 106);
        var mortar  = new Color(72,  68,  64);
        var stoneHi = new Color(155, 148, 138);

        const int grassH = 14;
        const int rowH   = 18;
        const int colW   = 44;

        sb.Draw(pixel, r, stone);
        sb.Draw(pixel, new Rectangle(r.X, r.Y,           r.Width, grassH), grass);
        sb.Draw(pixel, new Rectangle(r.X, r.Y + grassH,  r.Width, 3),      grassD);

        int stoneStart = r.Y + grassH + 3;

        for (int row = 0; stoneStart + row * rowH < r.Bottom; row++)
        {
            int sy     = stoneStart + row * rowH;
            int offset = (row % 2 == 0) ? 0 : colW / 2;
            int rowEnd = Math.Min(rowH, r.Bottom - sy);

            // Top highlight of each stone row
            sb.Draw(pixel, new Rectangle(r.X, sy, r.Width, 2), stoneHi);

            // Horizontal mortar below row
            if (sy + rowH < r.Bottom)
                sb.Draw(pixel, new Rectangle(r.X, sy + rowH, r.Width, 2), mortar);

            // Vertical mortar
            for (int x = r.X + offset; x < r.X + r.Width; x += colW)
                sb.Draw(pixel, new Rectangle(x, sy, 2, rowEnd), mortar);
        }
    }

    private void DrawHills(SpriteBatch sb, Texture2D pixel)
    {
        // Simple decorative sky clouds / hills
        var hillColor = new Color(55, 160, 55);
        int[] hills = { 100, 300, 600, 900, 1300, 1700, 2100, 2500, 2900 };
        foreach (var hx in hills)
            sb.Draw(pixel, new Rectangle(hx, 580, 180, 80), hillColor);
    }

    // -------------------------------------------------------------------------
    // Events
    // -------------------------------------------------------------------------

    private void OnPlayerDied()
    {
        if (GameManager.Lives > 1)
        {
            // Respawn after a pause (LoseLife called by InitGame/GameManager)
            _respawnTimer = 1.8f;
        }
        // GameManager.GameOver fires when Lives reaches 0, handled by MathNerdGame
        GameManager.LoseLife();
    }
}
