using Anserem.EmailProcessor.Application;
using Anserem.EmailProcessor.Domain;
using Anserem.EmailProcessor.Presentation;
using Xunit;
using Processor = Anserem.EmailProcessor.Application.EmailProcessor;

namespace Anserem.EmailProcessor.Tests;

public class EmailProcessorTests
{
    private static EmailAddress A(string value) => new(value);
    private static readonly DomainRule Tbank = new("tbank.ru", [A("i.ivanov@tbank.ru")], [A("t.tbankovich@tbank.ru"), A("v.veronickovna@tbank.ru")]);
    private static readonly DomainRule Alfa = new("alfa.com", [], [A("v.vladislavovich@alfa.com")]);
    private static EmailMessage Message(string to, string copy) => new(A("sender@example.org"), EmailParser.Parse(to), EmailParser.Parse(copy), [A("hidden@example.org")], "title", "body");

    [Fact]
    public void No_matching_domain_preserves_copy() => Assert.Equal("copy@example.org", EmailFormatter.Format(new Processor([Tbank]).Process(Message("to@example.org", "copy@example.org")).Copy));

    [Fact]
    public void Matching_domain_adds_replacements_and_preserves_unrelated_addresses() =>
        Assert.Equal("copy@example.org; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;", EmailFormatter.Format(new Processor([Tbank]).Process(Message("user@tbank.ru", "copy@example.org")).Copy));

    [Fact]
    public void Multiple_matching_domains_are_processed_independently() =>
        Assert.Equal("t.tbankovich@tbank.ru; v.veronickovna@tbank.ru; v.vladislavovich@alfa.com;", EmailFormatter.Format(new Processor([Tbank, Alfa]).Process(Message("user@tbank.ru; user@alfa.com", "")).Copy));

    [Fact]
    public void Exclusion_in_to_prevents_addition() => Assert.Empty(new Processor([Tbank]).Process(Message("i.ivanov@tbank.ru", "")).Copy);

    [Fact]
    public void Exclusion_in_copy_removes_all_replacements_of_active_domain() =>
        Assert.Equal("other@example.org", EmailFormatter.Format(new Processor([Tbank]).Process(Message("user@tbank.ru; i.ivanov@tbank.ru", "other@example.org; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru")).Copy));

    [Fact]
    public void Exclusion_for_one_domain_does_not_block_another() =>
        Assert.Equal("v.vladislavovich@alfa.com", EmailFormatter.Format(new Processor([Tbank, Alfa]).Process(Message("i.ivanov@tbank.ru; user@alfa.com", "")).Copy));

    [Fact]
    public void Existing_replacement_is_not_duplicated_and_to_address_is_not_copied() =>
        Assert.Equal("t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;", EmailFormatter.Format(new Processor([Tbank]).Process(Message("user@tbank.ru; t.tbankovich@tbank.ru", "t.tbankovich@tbank.ru")).Copy));

    [Fact]
    public void Replacement_in_copy_activates_rule_and_other_replacements_are_added() => Assert.Equal("t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;", EmailFormatter.Format(new Processor([Tbank]).Process(Message("user@example.org", "t.tbankovich@tbank.ru")).Copy));

    [Fact]
    public void Address_comparisons_are_case_insensitive() => Assert.Empty(new Processor([Tbank]).Process(Message("USER@TBANK.RU; I.IVANOV@TBANK.RU", "")).Copy);

    [Fact]
    public void Similar_but_not_equal_domain_does_not_activate_rule() => Assert.Empty(new Processor([Tbank]).Process(Message("user@not-tbank.ru", "")).Copy);

    [Fact]
    public void Other_message_fields_are_unchanged()
    {
        var source = Message("user@tbank.ru", "");
        var result = new Processor([Tbank]).Process(source);
        Assert.Equal(source.From, result.From);
        Assert.Equal(source.To, result.To);
        Assert.Equal(source.BlindCopy, result.BlindCopy);
        Assert.Equal(source.Title, result.Title);
        Assert.Equal(source.Body, result.Body);
    }
}
