using System.Collections.Immutable;
using Anserem.EmailProcessor.Domain;

namespace Anserem.EmailProcessor.Application;

/// <summary>
/// Applies <see cref="DomainRule"/> instances to an <see cref="EmailMessage"/>.
/// Rules are evaluated against the <em>original</em> recipient list — additions
/// made by one rule cannot activate another rule (no cascading).
/// </summary>
public sealed class EmailProcessor
{
    private readonly ImmutableArray<DomainRule> _rules;

    public EmailProcessor(IEnumerable<DomainRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = [.. rules];
    }

    public EmailMessage Process(EmailMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);

        // Snapshot recipients up-front: one rule's additions must not activate
        // another rule, and exclusions are evaluated against the original message.
        var recipients = message.To.AddRange(message.Copy);

        var copy = message.Copy.ToList();

        foreach (var rule in _rules)
        {
            if (!recipients.Any(address => address.BelongsTo(rule.Domain)))
                continue;

            if (recipients.Any(rule.ExcludedAddresses.Contains))
            {
                copy.RemoveAll(rule.ReplacementAddresses.Contains);
                continue;
            }

            foreach (var replacement in rule.ReplacementAddresses)
            {
                if (!message.To.Contains(replacement) && !copy.Contains(replacement))
                    copy.Add(replacement);
            }
        }

        return message with { Copy = [.. copy] };
    }
}