using System.Text.Json;
using Anserem.EmailProcessor.Domain;

namespace Anserem.EmailProcessor.Infrastructure;

public static class DomainRulesProvider
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static IReadOnlyList<DomainRule> Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!File.Exists(path))
            throw new FileNotFoundException($"Domain rules file not found: '{path}'.", path);

        List<RuleConfig>? entries;
        try
        {
            using var stream = File.OpenRead(path);
            entries = JsonSerializer.Deserialize<List<RuleConfig>>(stream, JsonOptions);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"Failed to parse domain rules file '{path}': {ex.Message}", ex);
        }

        if (entries is null || entries.Count == 0)
            throw new InvalidDataException($"Domain rules file '{path}' contains no rules.");

        var seenDomains = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<DomainRule>(entries.Count);

        foreach (var entry in entries)
        {
            var rule = ToDomainRule(entry, path);

            if (!seenDomains.Add(rule.Domain))
                throw new InvalidDataException($"Duplicate domain '{rule.Domain}' in '{path}'.");

            result.Add(rule);
        }

        return result;
    }

    private static DomainRule ToDomainRule(RuleConfig entry, string path)
    {
        if (string.IsNullOrWhiteSpace(entry.Domain))
            throw new InvalidDataException($"A rule in '{path}' has an empty domain.");

        try
        {
            return new DomainRule(
                entry.Domain.Trim(),
                [.. entry.ExcludedAddresses.Select(address => new EmailAddress(address))],
                [.. entry.ReplacementAddresses.Select(address => new EmailAddress(address))]);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidDataException(
                $"Invalid address in rule for domain '{entry.Domain}' in '{path}': {ex.Message}", ex);
        }
    }

    private sealed class RuleConfig
    {
        public string? Domain { get; init; }
        public List<string> ExcludedAddresses { get; init; } = [];
        public List<string> ReplacementAddresses { get; init; } = [];
    }
}