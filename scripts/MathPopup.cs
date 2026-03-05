using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MathNerd;

/// <summary>
/// Full-screen overlay drawn in screen space (no camera transform).
/// Handles all text input via Window.TextInput event.
/// </summary>
public class MathPopupUI
{
    public bool IsVisible { get; private set; }

    private readonly SpriteFont _font;
    private MathQuestion? _question;
    private string _input   = "";
    private string _feedback = "";
    private int _attemptsLeft;
    private bool _closing;
    private float _closeTimer;
    private bool _wasCorrect;
    private Action? _onSuccess;
    private Action? _onFail;

    private float _timeLeft;
    private const float TimeLimit   = 15f;
    private const int MaxAttempts = 3;

    public MathPopupUI(SpriteFont font, GameWindow window)
    {
        _font = font;
        window.TextInput += OnTextInput;
    }

    public void ShowQuestion(MathQuestion q, Action onSuccess, Action onFail)
    {
        _question     = q;
        _onSuccess    = onSuccess;
        _onFail       = onFail;
        _input        = "";
        _feedback     = "";
        _attemptsLeft = MaxAttempts;
        _closing      = false;
        _timeLeft     = TimeLimit;
        IsVisible     = true;
    }

    // -------------------------------------------------------------------------
    // Input
    // -------------------------------------------------------------------------

    private void OnTextInput(object? sender, TextInputEventArgs e)
    {
        if (!IsVisible || _closing) return;
        char c = e.Character;

        if (c == '\b')
        {
            if (_input.Length > 0) _input = _input[..^1];
        }
        else if (c == '\r' || c == '\n')
        {
            Submit();
        }
        else if (_input.Length < 20 &&
                 (char.IsDigit(c) || c == '-' || c == '/' || c == '.' || char.IsLetter(c)))
        {
            _input += c;
        }
    }

    private void Submit()
    {
        if (_question == null || _closing || string.IsNullOrWhiteSpace(_input)) return;

        if (_question.CheckAnswer(_input))
        {
            _wasCorrect = true;
            _feedback   = MathChallengeManager.GetRandomCorrectQuip();
            BeginClose(1.6f, _onSuccess);
        }
        else
        {
            _attemptsLeft--;
            _input = "";

            if (_attemptsLeft <= 0)
            {
                _wasCorrect = false;
                _feedback   = $"WRONG! Answer: {_question.CorrectAnswer}   {MathChallengeManager.GetRandomWrongQuip()}";
                BeginClose(2.2f, _onFail);
            }
            else
            {
                _feedback = $"{MathChallengeManager.GetRandomWrongQuip()}  ({_attemptsLeft} left)";
            }
        }
    }

    private void BeginClose(float delay, Action? callback)
    {
        _closing    = true;
        _closeTimer = delay;
        // store callback in onSuccess for unified handling
        _onSuccess  = callback;
        _onFail     = null;
    }

    // -------------------------------------------------------------------------
    // Update
    // -------------------------------------------------------------------------

    public void Update(float dt)
    {
        if (!IsVisible) return;

        if (!_closing)
        {
            _timeLeft -= dt;
            if (_timeLeft <= 0)
            {
                _timeLeft   = 0;
                _wasCorrect = false;
                _feedback   = $"TIME'S UP! Answer: {_question?.CorrectAnswer}   Tick tock, genius.";
                BeginClose(2.2f, _onFail);
            }
        }

        if (!_closing) return;
        _closeTimer -= dt;
        if (_closeTimer > 0) return;

        IsVisible = false;
        var cb    = _onSuccess;
        _question = null;
        _onSuccess = null;
        cb?.Invoke();
    }

    // -------------------------------------------------------------------------
    // Draw
    // -------------------------------------------------------------------------

    public void Draw(SpriteBatch sb, Texture2D pixel)
    {
        if (!IsVisible) return;

        // Dark overlay
        sb.Draw(pixel, new Rectangle(0, 0, 1280, 720), new Color(0, 0, 0, 190));

        // Panel
        var panel = new Rectangle(190, 110, 900, 500);
        sb.Draw(pixel, panel, new Color(18, 18, 35));
        DrawBorder(sb, pixel, panel, new Color(255, 210, 0), 3);

        float cy = panel.Y + 24;

        // Title
        DrawCentered(sb, "=== MATH CHALLENGE ===", cy, Color.Gold, 1.25f);
        cy += 44;

        // Category
        if (_question != null)
        {
            DrawCentered(sb, CategoryLabel(_question.Category), cy, new Color(160, 160, 160), 0.72f);
            cy += 26;
        }

        DrawHRule(sb, pixel, panel, cy); cy += 14;

        // Question lines
        if (_question != null)
        {
            foreach (var line in _question.QuestionText.Split('\n'))
            {
                DrawCentered(sb, line.Trim(), cy, Color.White, 0.92f);
                cy += 32;
            }
        }

        DrawHRule(sb, pixel, panel, cy); cy += 18;

        // Input box
        var inputBox = new Rectangle(280, (int)cy, 720, 46);
        sb.Draw(pixel, inputBox, new Color(8, 8, 20));
        DrawBorder(sb, pixel, inputBox, Color.CornflowerBlue, 2);

        string display = _input.Length > 0 ? _input + "|" : "type your answer and press ENTER";
        Color  inputCol = _input.Length > 0 ? Color.White : new Color(90, 90, 90);
        DrawCenteredIn(sb, display, inputBox, inputCol, 0.88f);
        cy += 60;

        // Feedback
        if (_feedback.Length > 0)
        {
            Color fbCol = _wasCorrect ? new Color(80, 230, 100) : new Color(255, 110, 50);
            DrawCentered(sb, _feedback, cy, fbCol, 0.72f);
            cy += 28;
        }

        // Attempts bar
        cy = panel.Bottom - 66f;
        DrawCentered(sb, AttemptsBar(), cy, new Color(200, 200, 80), 0.68f);

        // Timer bar
        float fraction  = _timeLeft / TimeLimit;
        var timerBg     = new Rectangle(panel.X + 20, panel.Bottom - 44, panel.Width - 40, 14);
        var timerFill   = new Rectangle(timerBg.X, timerBg.Y, (int)(timerBg.Width * fraction), timerBg.Height);
        Color timerCol  = fraction > 0.5f ? new Color(50, 200, 80)
                        : fraction > 0.25f ? new Color(230, 180, 20)
                        : new Color(220, 50, 30);
        sb.Draw(pixel, timerBg,  new Color(30, 30, 30));
        sb.Draw(pixel, timerFill, timerCol);
        DrawBorder(sb, pixel, timerBg, new Color(100, 100, 100), 1);

        string timerLabel = $"{(int)Math.Ceiling(_timeLeft)}s";
        DrawCenteredIn(sb, timerLabel, timerBg, timerCol, 0.6f);

        // Hint
        DrawCentered(sb, "[ ENTER = submit ]", panel.Bottom - 22f, new Color(100, 100, 100), 0.6f);
    }

    // -------------------------------------------------------------------------
    // Draw helpers
    // -------------------------------------------------------------------------

    private void DrawCentered(SpriteBatch sb, string text, float y, Color color, float scale)
    {
        var size = _font.MeasureString(text) * scale;
        sb.DrawString(_font, text, new Vector2(640 - size.X / 2f, y),
            color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }

    private void DrawCenteredIn(SpriteBatch sb, string text, Rectangle box, Color color, float scale)
    {
        var size = _font.MeasureString(text) * scale;
        sb.DrawString(_font, text,
            new Vector2(box.X + box.Width / 2f - size.X / 2f, box.Y + box.Height / 2f - size.Y / 2f),
            color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }

    private static void DrawHRule(SpriteBatch sb, Texture2D px, Rectangle panel, float y)
    {
        sb.Draw(px, new Rectangle(panel.X + 12, (int)y, panel.Width - 24, 1), new Color(60, 60, 60));
    }

    private static void DrawBorder(SpriteBatch sb, Texture2D px, Rectangle r, Color c, int t)
    {
        sb.Draw(px, new Rectangle(r.X,         r.Y,          r.Width,  t), c);
        sb.Draw(px, new Rectangle(r.X,         r.Bottom - t, r.Width,  t), c);
        sb.Draw(px, new Rectangle(r.X,         r.Y,          t, r.Height), c);
        sb.Draw(px, new Rectangle(r.Right - t, r.Y,          t, r.Height), c);
    }

    private string AttemptsBar() => _attemptsLeft switch
    {
        3 => "Brain cells: [###]",
        2 => "Brain cells: [##.]  (getting nervous?)",
        1 => "Brain cells: [#..]  LAST CHANCE, GENIUS",
        _ => "Brain cells: [...] (please send help)",
    };

    private static string CategoryLabel(MathCategory cat) => cat switch
    {
        MathCategory.Easy      => "[ Easy Mode - the nerd is embarrassed for you ]",
        MathCategory.Negative  => "[ Negative Numbers - welcome to the dark side ]",
        MathCategory.Fractions => "[ Fractions - humanity's greatest mistake ]",
        MathCategory.Powers    => "[ Powers - with great exponents comes great responsibility ]",
        MathCategory.Algebra   => "[ Algebra - face your destiny, mortal ]",
        _                      => "[ ??? ]",
    };
}
