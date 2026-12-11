using System.Globalization;
using NorthPole.Deliveries.Api;

namespace NorthPole.Deliveries.Api.Tests;

public class DispatchScorerTests
{
    [Theory]
    [InlineData("L4B", "4.8")]
    [InlineData("R3A-L4B", "7.8")]
    [InlineData("L12A", "12.0")]
    public void ScoresValidTokens(string dispatch, string expectedScore)
    {
        var parsed = DispatchScorer.TryScore(dispatch, out var score);

        Assert.True(parsed);
        Assert.Equal(decimal.Parse(expectedScore, CultureInfo.InvariantCulture), score);
    }

    [Theory]
    [InlineData("L4B-R3A-H2C-T2E-S1D", "22.0")] // issue example: both bonuses
    [InlineData("L1A-R2B", "5.8")]              // route right after load doubles
    [InlineData("T1A-S1A", "4.0")]              // chimney stop right after takeoff triples
    [InlineData("L1A-R1A-R1A", "4.0")]          // only the immediately following route doubles
    [InlineData("T2A-S1D-S1D", "8.4")]          // only the immediately following stop triples
    [InlineData("L1A-H1A-R1A", "3.0")]          // a non-adjacent load earns no bonus
    [InlineData("L1A-R12A", "25.0")]            // multi-digit count inside a bonus pair
    public void AppliesImmediateOrderBonuses(string dispatch, string expectedScore)
    {
        var parsed = DispatchScorer.TryScore(dispatch, out var score);

        Assert.True(parsed);
        Assert.Equal(decimal.Parse(expectedScore, CultureInfo.InvariantCulture), score);
    }

    [Theory]
    [InlineData("")]
    [InlineData("L0A")]
    [InlineData("X1A")]
    [InlineData("L1Z")]
    [InlineData("L1A--R1A")]
    [InlineData("L1Agarbage")]
    [InlineData("L1A-R1Z")]     // a bonus pair with an invalid grade is still rejected whole
    [InlineData("L1A-R1A-H0A")] // an invalid token after a bonus pair rejects the whole dispatch
    [InlineData("X1A-T1A-S1A")] // an invalid token before a bonus pair rejects the whole dispatch
    public void RejectsInvalidDispatches(string dispatch)
    {
        var parsed = DispatchScorer.TryScore(dispatch, out var score);

        Assert.False(parsed);
        Assert.Equal(0m, score);
    }
}
