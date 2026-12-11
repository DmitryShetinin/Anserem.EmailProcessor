using System.Collections.Immutable;

namespace Anserem.EmailProcessor.Domain;

public sealed record EmailMessage(
    EmailAddress? From,
    ImmutableArray<EmailAddress> To,
    ImmutableArray<EmailAddress> Copy,
    ImmutableArray<EmailAddress> BlindCopy,
    string Title,
    string Body);