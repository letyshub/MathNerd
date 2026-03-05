using System;

namespace MathNerd;

public static class MathChallengeManager
{
    private static readonly Random Rng = new();

    private static readonly string[] WrongAnswerQuips =
    {
        "404: Brain Not Found.",
        "Einstein is rotating in his grave at 3000 RPM.",
        "Your calculator just filed for emotional damages.",
        "This answer has been reported to the Math Police.",
        "Even my grandma's goldfish got this right.",
        "BEEP BOOP INCORRECT. Are you even trying?",
        "Mathematically speaking: yikes.",
        "Pythagoras would like a word with you.",
        "ERROR: Intelligence underflow detected.",
        "The answer was right there! ...No it wasn't. But try again.",
        "A noble attempt. Tragically wrong, but noble.",
        "Your math teacher just felt a great disturbance in the Force.",
        "Studies show 100% of people who got this wrong were you.",
    };

    private static readonly string[] CorrectAnswerQuips =
    {
        "NERDALICIOUS!",
        "By Euler's formula, you are MAGNIFICENT!",
        "Achievement Unlocked: Basic Literacy (Math Edition)",
        "The calculator shed a single tear of joy.",
        "Gauss would be proud. Probably.",
        "Your brain cells are finally pulling their weight!",
        "CORRECT! Please don't let it go to your head.",
        "Wow, someone actually paid attention in class!",
        "Newton just high-fived you from beyond the grave.",
        "You passed! The nerd breathes a sigh of relief.",
        "Incredible. Genuinely did not see that coming.",
        "Your IQ has been temporarily upgraded.",
    };

    public static string GetRandomWrongQuip() =>
        WrongAnswerQuips[Rng.Next(WrongAnswerQuips.Length)];

    public static string GetRandomCorrectQuip() =>
        CorrectAnswerQuips[Rng.Next(CorrectAnswerQuips.Length)];

    public static MathQuestion GenerateQuestion(MathCategory category) => category switch
    {
        MathCategory.Easy      => GenerateEasyQuestion(),
        MathCategory.Negative  => GenerateNegativeQuestion(),
        MathCategory.Fractions => GenerateFractionQuestion(),
        MathCategory.Powers    => GeneratePowerQuestion(),
        MathCategory.Algebra   => GenerateAlgebraQuestion(),
        _                      => GenerateEasyQuestion(),
    };

    // -------------------------------------------------------------------------
    // Question generators
    // -------------------------------------------------------------------------

    private static MathQuestion GenerateEasyQuestion()
    {
        int op = Rng.Next(3);
        int a = Rng.Next(2, 13);
        int b = Rng.Next(2, 13);

        return op switch
        {
            0 => Q($"Quick! The cafeteria bully demands {a} + {b} apples OR ELSE!\nWhat is {a} + {b}?",
                   a + b, MathCategory.Easy),
            1 => Q($"Simple subtraction. Even your pet rock can do this.\n{a + b} - {b} = ?",
                   a, MathCategory.Easy),
            _ => Q($"Your calculator is judging you. Prove it wrong:\n{a} x {b} = ?",
                   a * b, MathCategory.Easy),
        };
    }

    private static MathQuestion GenerateNegativeQuestion()
    {
        int a = Rng.Next(1, 10);
        int b = Rng.Next(1, 10);

        if (Rng.Next(2) == 0)
            return Q($"Welcome to the DARK SIDE of math!\n(-{a}) + (-{b}) = ?",
                     -(a + b), MathCategory.Negative);

        return Q($"Even the numbers here are depressed.\n(-{a}) x {b} = ?",
                 -(a * b), MathCategory.Negative);
    }

    private static MathQuestion GenerateFractionQuestion()
    {
        int[] denoms = { 2, 3, 4, 5, 6, 8, 10 };
        int d  = denoms[Rng.Next(denoms.Length)];
        int n1 = Rng.Next(1, d);
        int n2 = Rng.Next(1, d);
        int sumN  = n1 + n2;
        float result = (float)sumN / d;

        string correctStr = sumN % d == 0
            ? (sumN / d).ToString()
            : (GCD(sumN, d) == 1 ? $"{sumN}/{d}" : $"{sumN / GCD(sumN, d)}/{d / GCD(sumN, d)}");

        return new MathQuestion
        {
            QuestionText  = $"Fractions: nature's cruelest invention.\n{n1}/{d} + {n2}/{d} = ?\n(answer as fraction like 3/4 or whole number)",
            CorrectAnswer = correctStr,
            NumericAnswer = result,
            Tolerance     = 0.06f,
            Category      = MathCategory.Fractions,
        };
    }

    private static MathQuestion GeneratePowerQuestion()
    {
        int[][] pairs = { new[]{2,2}, new[]{2,3}, new[]{2,4}, new[]{3,2}, new[]{3,3}, new[]{4,2}, new[]{5,2}, new[]{10,2} };
        var pair = pairs[Rng.Next(pairs.Length)];
        int b = pair[0], e = pair[1];
        return Q($"POWER SURGE! Calculate:\n{b} to the power of {e} = ?\n(that's {b}^{e})",
                 (int)Math.Pow(b, e), MathCategory.Powers);
    }

    private static MathQuestion GenerateAlgebraQuestion()
    {
        int a = Rng.Next(2, 6);
        int x = Rng.Next(1, 11);
        int b = Rng.Next(1, 11);
        return Q($"ALGEBRA! The final boss of elementary school!\n{a}x + {b} = {a * x + b}\nWhat is x?",
                 x, MathCategory.Algebra);
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    private static MathQuestion Q(string text, int answer, MathCategory cat) => new()
    {
        QuestionText  = text,
        CorrectAnswer = answer.ToString(),
        NumericAnswer = answer,
        Category      = cat,
    };

    private static int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);
}
