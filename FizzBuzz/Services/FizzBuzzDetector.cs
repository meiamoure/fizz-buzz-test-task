using System.Text;
using FizzBuzz.Models;

namespace FizzBuzz.Services;

/// <summary>
/// Performs FizzBuzz replacement for words in a text.
/// </summary>
public sealed class FizzBuzzDetector
{
    private const string FizzWord = "Fizz";
    private const string BuzzWord = "Buzz";
    private const string FizzBuzzWord = "FizzBuzz";

    /// <summary>
    /// Processes input text and returns FizzBuzz result.
    /// </summary>
    public FizzBuzzResult GetOverlappings(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (string.IsNullOrWhiteSpace(input))
        {
            throw new ArgumentException(
                "Input string cannot be empty.",
                nameof(input));
        }

        var output = new StringBuilder(input.Length);
        var currentWord = new StringBuilder();

        var wordIndex = 0;
        var overlapCount = 0;

        foreach (var character in input)
        {
            if (char.IsLetterOrDigit(character))
            {
                currentWord.Append(character);
                continue;
            }

            ProcessCurrentWord();

            output.Append(character);
        }

        ProcessCurrentWord();

        return new FizzBuzzResult(
            output.ToString(),
            overlapCount);

        void ProcessCurrentWord()
        {
            if (currentWord.Length == 0)
            {
                return;
            }

            wordIndex++;

            var replacement = GetReplacement(wordIndex);

            if (replacement is not null)
            {
                output.Append(replacement);
                overlapCount++;
            }
            else
            {
                output.Append(currentWord);
            }

            currentWord.Clear();
        }
    }

    private static string? GetReplacement(int wordIndex)
    {
        var multipleOfThree = wordIndex % 3 == 0;
        var multipleOfFive = wordIndex % 5 == 0;

        if (multipleOfThree && multipleOfFive)
        {
            return FizzBuzzWord;
        }

        if (multipleOfThree)
        {
            return FizzWord;
        }

        if (multipleOfFive)
        {
            return BuzzWord;
        }

        return null;
    }
}