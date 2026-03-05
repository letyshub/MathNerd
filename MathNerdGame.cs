using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MathNerd;

public class MathNerdGame : Game
{
    private readonly GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch = null!;
    private Texture2D _pixel = null!;
    private SpriteFont _font = null!;

    private Level _level = null!;
    private MathPopupUI _popup = null!;
    private HUD _hud = null!;

    private float _gameOverDelay = -1f;

    public MathNerdGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 1280,
            PreferredBackBufferHeight = 720,
        };
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.Title = "MathNerd — Where Dreams Go to Be Divided";
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });

        _font = Content.Load<SpriteFont>("Fonts/DefaultFont");

        InitGame();

        GameManager.GameOver += () => _gameOverDelay = 2.5f;
    }

    private void InitGame()
    {
        GameManager.Initialize();
        _popup = new MathPopupUI(_font, Window);
        GameManager.Popup = _popup;
        _hud = new HUD(_font);
        _level = new Level(_pixel, _font);
        _level.RespawnRequested += () => InitGame();
    }

    protected override void Update(GameTime gameTime)
    {
        float dt = Math.Min((float)gameTime.ElapsedGameTime.TotalSeconds, 0.05f);
        var keys = Keyboard.GetState();

        if (keys.IsKeyDown(Keys.Escape))
            Exit();

        if (_gameOverDelay > 0)
        {
            _gameOverDelay -= dt;
            if (_gameOverDelay <= 0) InitGame();
            base.Update(gameTime);
            return;
        }

        if (_popup.IsVisible)
            _popup.Update(dt);
        else
            _level.Update(dt, keys);

        _hud.Update(dt);
        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(102, 178, 255));

        // World pass — camera-transformed
        _spriteBatch.Begin(transformMatrix: _level.Camera.Transform, samplerState: SamplerState.PointClamp);
        _level.DrawWorld(_spriteBatch, _pixel, _font);
        _spriteBatch.End();

        // Screen pass — HUD + popup (no camera)
        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
        _hud.Draw(_spriteBatch, _pixel);
        _popup.Draw(_spriteBatch, _pixel);
        if (_gameOverDelay > 0)
            DrawCenteredText(_spriteBatch, "GAME OVER\nYour GPA just tanked.", 1.4f, Color.Red);
        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void DrawCenteredText(SpriteBatch sb, string text, float scale, Color color)
    {
        sb.Draw(_pixel, new Rectangle(0, 0, 1280, 720), new Color(0, 0, 0, 180));
        foreach (var (line, i) in text.Split('\n').Select((l, i) => (l, i)))
        {
            var size = _font.MeasureString(line) * scale;
            sb.DrawString(_font, line,
                new Vector2(640 - size.X / 2f, 300 + i * size.Y),
                color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }
    }
}
