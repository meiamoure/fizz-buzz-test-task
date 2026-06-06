# FizzBuzz Detector

## Overview

This project implements a custom FizzBuzz algorithm that processes only alphanumeric words within a text.

The application replaces:

- every 3rd word with **Fizz**
- every 5th word with **Buzz**
- every 15th word with **FizzBuzz**

The algorithm preserves all original separators, punctuation marks, and whitespace characters.

## Requirements

- .NET 8 SDK

## Rules

The algorithm processes only alphanumeric words (`A-Z`, `a-z`, `0-9`).

All other characters are treated as separators and remain unchanged in the output.

### Overlap Counting

- Fizz = 1
- Buzz = 1
- FizzBuzz = 1

## Build

```bash
dotnet build
```

## Run Tests

```bash
dotnet test
```

## Unit Tests

The solution contains unit tests covering:

- Fizz replacement
- Buzz replacement
- FizzBuzz replacement
- Correct overlap counting
- Punctuation preservation
- Multiple separators handling
- Null input validation
- Empty input validation