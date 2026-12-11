using Anserem.EmailProcessor.Infrastructure;
using Xunit;

namespace Anserem.EmailProcessor.Tests;

public sealed class DomainRulesProviderTests : IDisposable
{
    private readonly List<string> _tempFiles = [];

    private string WriteTempFile(string content)
    {
        var path = Path.Combine(Path.GetTempPath(), $"rules-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, content);
        _tempFiles.Add(path);
        return path;
    }

    [Fact]
    public void Load_throws_on_empty_path() =>
        Assert.Throws<ArgumentException>(() => DomainRulesProvider.Load(""));

    [Fact]
    public void Load_throws_when_file_missing() =>
        Assert.Throws<FileNotFoundException>(
            () => DomainRulesProvider.Load("/does/not/exist.json"));

    [Fact]
    public void Load_throws_when_file_contains_empty_array()
    {
        var path = WriteTempFile("[]");
        Assert.Throws<InvalidDataException>(() => DomainRulesProvider.Load(path));
    }

    [Fact]
    public void Load_throws_when_file_contains_null()
    {
        var path = WriteTempFile("null");
        Assert.Throws<InvalidDataException>(() => DomainRulesProvider.Load(path));
    }

    [Fact]
    public void Load_throws_on_malformed_json()
    {
        var path = WriteTempFile("{ not-json");
        Assert.Throws<InvalidDataException>(() => DomainRulesProvider.Load(path));
    }

    [Fact]
    public void Load_throws_when_domain_is_empty()
    {
        var path = WriteTempFile("""
            [{"domain":"","excludedAddresses":[],"replacementAddresses":[]}]
            """);
        Assert.Throws<InvalidDataException>(() => DomainRulesProvider.Load(path));
    }

    [Fact]
    public void Load_throws_on_duplicate_domains()
    {
        var path = WriteTempFile("""
            [
              {"domain":"example.com","excludedAddresses":[],"replacementAddresses":[]},
              {"domain":"EXAMPLE.COM","excludedAddresses":[],"replacementAddresses":[]}
            ]
            """);
        Assert.Throws<InvalidDataException>(() => DomainRulesProvider.Load(path));
    }

    [Fact]
    public void Load_throws_on_invalid_email_in_config()
    {
        var path = WriteTempFile("""
            [{"domain":"example.com","excludedAddresses":["bad-email"],"replacementAddresses":[]}]
            """);
        Assert.Throws<InvalidDataException>(() => DomainRulesProvider.Load(path));
    }

    [Fact]
    public void Load_parses_valid_config()
    {
        var path = WriteTempFile("""
            [{
              "domain":"example.com",
              "excludedAddresses":["a@example.com"],
              "replacementAddresses":["b@example.com","c@example.com"]
            }]
            """);

        var rules = DomainRulesProvider.Load(path);

        var rule = Assert.Single(rules);
        Assert.Equal("example.com", rule.Domain);
        Assert.Single(rule.ExcludedAddresses);
        Assert.Equal(2, rule.ReplacementAddresses.Length);
    }

    [Fact]
    public void Load_accepts_empty_excluded_list()
    {
        var path = WriteTempFile("""
            [{"domain":"vtb.ru","excludedAddresses":[],"replacementAddresses":["a@vtb.ru"]}]
            """);
        var rule = Assert.Single(DomainRulesProvider.Load(path));
        Assert.Empty(rule.ExcludedAddresses);
    }

    public void Dispose()
    {
        foreach (var file in _tempFiles)
        {
            try { File.Delete(file); }
            catch { /* best-effort cleanup */ }
        }
    }
}