using System;
using System.Globalization;

namespace MathNerd;

public enum MathCategory
{
    Easy,
    Negative,
    Fractions,
    Powers,
    Algebra
}

public class MathQuestion
{
    public string QuestionText { get; set; } = "";
    public string CorrectAnswer { get; set; } = "";
    public MathCategory Category { get; set; }
    public float? NumericAnswer { get; set; }
    public float Tolerance { get; set; } = 0.01f;

    public bool CheckAnswer(string userAnswer)
    {
        userAnswer = userAnswer.Trim().Replace(",", ".");

        // Strip "x = " prefix for algebra answers
        if (userAnswer.StartsWith("x=", StringComparison.OrdinalIgnoreCase))
            userAnswer = userAnswer[2..].Trim();
        else if (userAnswer.StartsWith("x =", StringComparison.OrdinalIgnoreCase))
            userAnswer = userAnswer[3..].Trim();

        // Try fraction format (e.g., "3/4")
        if (userAnswer.Contains('/'))
        {
            var parts = userAnswer.Split('/');
            if (parts.Length == 2 &&
                float.TryParse(parts[0].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out float num) &&
                float.TryParse(parts[1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out float den) &&
                den != 0)
            {
                float fracVal = num / den;
                if (NumericAnswer.HasValue)
                    return Math.Abs(fracVal - NumericAnswer.Value) < Tolerance;
            }
        }

        // Try numeric format
        if (NumericAnswer.HasValue &&
            float.TryParse(userAnswer, NumberStyles.Any, CultureInfo.InvariantCulture, out float val))
            return Math.Abs(val - NumericAnswer.Value) < Tolerance;

        // String comparison fallback
        return string.Equals(userAnswer, CorrectAnswer.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
