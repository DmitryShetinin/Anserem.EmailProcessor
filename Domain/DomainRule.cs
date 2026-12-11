using System.Collections.Immutable;

namespace Anserem.EmailProcessor.Domain;

public sealed record DomainRule(
    string Domain,
    ImmutableArray<EmailAddress> ExcludedAddresses,
    ImmutableArray<EmailAddress> ReplacementAddresses);