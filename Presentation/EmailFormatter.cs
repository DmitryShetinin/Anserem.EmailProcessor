using Anserem.EmailProcessor.Domain;

namespace Anserem.EmailProcessor.Presentation;

public static class EmailFormatter
{
    /// <summary>
    /// Formats addresses for display: single address as-is, multiple — joined
    /// with <c>"; "</c> and a trailing <c>";"</c> (the format the CLI historically emits).
    /// </summary>
    public static string Format(IEnumerable<EmailAddress> addresses)
    {
        ArgumentNullException.ThrowIfNull(addresses);

        var values = addresses.Select(address => address.Value).ToArray();
        return values.Length switch
        {
            0 => string.Empty,
            1 => values[0],
            _ => string.Join("; ", values) + ";"
        };
    }
}