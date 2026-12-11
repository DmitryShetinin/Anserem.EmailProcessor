using System.Collections.Immutable;
using Anserem.EmailProcessor.Domain;

namespace Anserem.EmailProcessor.Presentation;

public static class EmailParser
{
    /// <summary>
    /// Parses a semicolon-separated list of addresses. Empty segments are ignored;
    /// surrounding whitespace is trimmed. Returns an empty array for null/whitespace input.
    /// </summary>
    public static ImmutableArray<EmailAddress> Parse(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return [];

        return [.. input
            .Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Select(value => new EmailAddress(value))];
    }
}