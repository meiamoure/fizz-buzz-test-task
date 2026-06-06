namespace FizzBuzz.Models;

/// <summary>
/// Represents the result of FizzBuzz processing
/// </summary>
public sealed record FizzBuzzResult(
    string Output,
    int Count);
