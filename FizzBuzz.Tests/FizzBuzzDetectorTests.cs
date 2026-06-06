using FizzBuzz.Services;

namespace FizzBuzz.Tests;

public sealed class FizzBuzzDetectorTests
{
    private readonly FizzBuzzDetector detector = new();

    [Fact]
    public void GetOverlappings_ShouldReplaceThirdWord()
    {
        var result = this.detector.GetOverlappings(
            "one two three");

        Assert.Equal(
            "one two Fizz",
            result.Output);

        Assert.Equal(1, result.Count);
    }

    [Fact]
    public void GetOverlappings_ShouldReplaceFifthWord()
    {
        var result = this.detector.GetOverlappings(
            "one two three four five");

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetOverlappings_ShouldReplaceFifteenthWordWithFizzBuzz()
    {
        var input =
            "1 2 3 4 5 6 7 8 9 10 11 12 13 14 15";

        var result =
            this.detector.GetOverlappings(input);

        Assert.Contains(
            "FizzBuzz",
            result.Output);
    }

    [Fact]
    public void GetOverlappings_ShouldPreservePunctuation()
    {
        var result =
            this.detector.GetOverlappings(
                "Hello, world! test.");

        Assert.Equal(
            "Hello, world! Fizz.",
            result.Output);
    }

    [Fact]
    public void GetOverlappings_ShouldHandleMultipleSpaces()
    {
        var result =
            this.detector.GetOverlappings(
                "one     two     three");

        Assert.Contains(
            "Fizz",
            result.Output);
    }

    [Fact]
    public void GetOverlappings_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => this.detector.GetOverlappings(null!));
    }

    [Fact]
    public void GetOverlappings_ShouldThrowArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => this.detector.GetOverlappings(string.Empty));
    }

    [Fact]
    public void GetOverlappings_ShouldCountOverlapsCorrectly()
    {
        const string input =
            "one two three four five six seven eight nine ten";

        var result =
            this.detector.GetOverlappings(input);

        Assert.Equal(5, result.Count);
    }
}