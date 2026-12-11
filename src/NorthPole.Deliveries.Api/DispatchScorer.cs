using System.Globalization;

namespace NorthPole.Deliveries.Api;

public static class DispatchScorer
{
    public static bool TryScore(string? dispatch, out decimal score)
    {
        score = 0m;

        if (string.IsNullOrWhiteSpace(dispatch))
        {
            return false;
        }

        char? previousAction = null;

        foreach (var token in dispatch.Split('-', StringSplitOptions.None))
        {
            if (token.Length < 3)
            {
                score = 0m;
                return false;
            }

            var action = token[0];
            var grade = token[^1];
            var countText = token.AsSpan(1, token.Length - 2);

            if (!IsAction(action)
                || !int.TryParse(countText, NumberStyles.None, CultureInfo.InvariantCulture, out var count)
                || count <= 0)
            {
                score = 0m;
                return false;
            }

            var factor = GradeFactor(grade);
            if (factor == 0m)
            {
                score = 0m;
                return false;
            }

            score += count * factor * OrderBonus(previousAction, action);
            previousAction = action;
        }

        return true;
    }

    // Bonuses depend only on the immediately preceding token.
    private static decimal OrderBonus(char? previousAction, char action) => (previousAction, action) switch
    {
        ('L', 'R') => 2m,
        ('T', 'S') => 3m,
        _ => 1m
    };

    private static bool IsAction(char action) => action is 'L' or 'H' or 'R' or 'T' or 'S';

    private static decimal GradeFactor(char grade) => grade switch
    {
        'A' => 1.0m,
        'B' => 1.2m,
        'C' => 1.4m,
        'D' => 1.6m,
        'E' => 1.8m,
        _ => 0m
    };
}
