using System;

namespace MathNerd;

public static class GameManager
{
    public static int Lives { get; private set; }
    public static int Score { get; private set; }
    public static MathPopupUI? Popup { get; set; }

    public static event Action? LivesChanged;
    public static event Action? ScoreChanged;
    public static event Action? GameOver;

    public static void Initialize()
    {
        Lives = 3;
        Score = 0;
    }

    public static void AddScore(int pts)
    {
        Score += pts;
        ScoreChanged?.Invoke();
    }

    public static void LoseLife()
    {
        Lives = Math.Max(0, Lives - 1);
        LivesChanged?.Invoke();
        if (Lives == 0) GameOver?.Invoke();
    }

    public static void ShowChallenge(MathCategory cat, Action onSuccess, Action onFail)
    {
        if (Popup == null) return;
        var q = MathChallengeManager.GenerateQuestion(cat);
        Popup.ShowQuestion(q, onSuccess, onFail);
    }
}
