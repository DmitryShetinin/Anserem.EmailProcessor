using System.Net.Mail;

namespace Anserem.EmailProcessor.Domain;

public sealed class EmailAddress : IEquatable<EmailAddress>
{
    public string Value { get; }
    public string Domain => Value[(Value.LastIndexOf('@') + 1)..];

    public EmailAddress(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var trimmed = value.Trim();
        try
        {
            var parsed = new MailAddress(trimmed);
            if (!string.Equals(parsed.Address, trimmed, StringComparison.OrdinalIgnoreCase) ||
                trimmed.Count(c => c == '@') != 1)
                throw new FormatException();
        }
        catch (FormatException)
        {
            throw new ArgumentException($"Invalid email address: '{value}'.", nameof(value));
        }

        Value = trimmed;
    }

    public bool BelongsTo(string domain) =>
        string.Equals(Domain, domain, StringComparison.OrdinalIgnoreCase);

    public bool Equals(EmailAddress? other) =>
        other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => obj is EmailAddress other && Equals(other);
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Value);
    public override string ToString() => Value;
}