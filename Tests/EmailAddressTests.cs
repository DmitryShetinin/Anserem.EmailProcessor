using Anserem.EmailProcessor.Domain;
using Xunit;

namespace Anserem.EmailProcessor.Tests;

public class EmailAddressTests
{
    [Theory]
    [InlineData("a@example.com")]
    [InlineData("  a@example.com  ")]
    [InlineData("USER@EXAMPLE.COM")]
    public void Accepts_valid_addresses(string input) =>
        Assert.False(string.IsNullOrWhiteSpace(new EmailAddress(input).Value));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not-an-email")]
    [InlineData("a@b@c.com")]
    [InlineData("Test <a@b.com>")]           // display name must be rejected
    [InlineData("@example.com")]
    [InlineData("user@")]
    public void Rejects_invalid_addresses(string input) =>
        Assert.Throws<ArgumentException>(() => new EmailAddress(input));

    [Fact]
    public void Domain_is_extracted_after_last_at()
    {
        Assert.Equal("example.com", new EmailAddress("a.b@example.com").Domain);
        Assert.Equal("sub.example.co.uk", new EmailAddress("x@sub.example.co.uk").Domain);
    }

    [Fact]
    public void BelongsTo_is_case_insensitive() =>
        Assert.True(new EmailAddress("a@tbank.ru").BelongsTo("TBANK.RU"));

    [Fact]
    public void Equality_is_case_insensitive()
    {
        var a = new EmailAddress("User@Example.com");
        var b = new EmailAddress("user@example.com");
        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }
}