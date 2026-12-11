using Anserem.EmailProcessor.Domain;
using Anserem.EmailProcessor.Presentation;
using Xunit;

namespace Anserem.EmailProcessor.Tests;

public class EmailParserTests
{
    [Fact]
    public void Parses_multiple_addresses_and_optional_trailing_separator() => Assert.Equal(new[] { new EmailAddress("a@example.com"), new EmailAddress("b@example.com") }, EmailParser.Parse(" a@example.com ; b@example.com; "));

    [Fact]
    public void Invalid_address_throws_clear_validation_error() => Assert.Contains("Invalid email address", Assert.Throws<ArgumentException>(() => EmailParser.Parse("not-an-email")).Message);

    [Fact]
    public void Formatter_obeys_single_multiple_and_empty_formats()
    {
        Assert.Equal("a@example.com", EmailFormatter.Format([new EmailAddress("a@example.com")]));
        Assert.Equal("a@example.com; b@example.com;", EmailFormatter.Format([new EmailAddress("a@example.com"), new EmailAddress("b@example.com")]));
        Assert.Equal(string.Empty, EmailFormatter.Format(Array.Empty<EmailAddress>()));
    }
}
