using Xunit;

namespace EmailCopyRules.Tests;

public class EmailProcessorTests
{
    private readonly EmailProcessor processor = new(DomainRule.DefaultRules);

    [Theory]
    [InlineData("q.qweshnikov@batut.com; w.petrov@alfa.com;", "f.patit@buisness.com",
        "f.patit@buisness.com; v.vladislavovich@alfa.com;")]
    [InlineData("t.kogni@acl.com", "i.ivanov@tbank.ru", "i.ivanov@tbank.ru")]
    [InlineData("t.kogni@acl.com; i.ivanov@tbank.ru",
        "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru", "e.gras@tbank.ru")]
    [InlineData("z.xcy@email.com", "p.rivet@email.com", "p.rivet@email.com")]
    public void MatchesExamplesFromTask(string to, string copy, string expected)
    {
        var email = new Email { To = to, Copy = copy };

        Assert.Equal(expected, processor.GetCopy(email));
    }

    [Theory]
    [InlineData("petrov@tbank.ru", "", "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;")]
    [InlineData("", "petrov@vtb.ru", "petrov@vtb.ru; a.aleksandrov@vtb.ru;")]
    public void AddsCopiesWhenOneFieldIsEmpty(string to, string copy, string expected)
    {
        var email = new Email { To = to, Copy = copy };

        Assert.Equal(expected, processor.GetCopy(email));
    }

    [Theory]
    [InlineData("t.tbankovich@tbank.ru", "", "v.veronickovna@tbank.ru")]
    [InlineData("petrov@alfa.com", "V.VLADISLAVOVICH@ALFA.COM", "V.VLADISLAVOVICH@ALFA.COM")]
    public void SkipsAddressesAlreadyInToOrCopy(string to, string copy, string expected)
    {
        var email = new Email { To = to, Copy = copy };

        Assert.Equal(expected, processor.GetCopy(email));
    }

    [Fact]
    public void ExceptionRemovesTheOnlyCopy()
    {
        var email = new Email { To = "s.sergeev@alfa.com", Copy = "v.vladislavovich@alfa.com" };

        Assert.Equal("", processor.GetCopy(email));
    }

    [Fact]
    public void ExceptionOnlyAffectsItsOwnDomain()
    {
        var email = new Email
        {
            To = "petrov@alfa.com; i.ivanov@tbank.ru; smirnov@vtb.ru;",
            Copy = "t.tbankovich@tbank.ru"
        };

        Assert.Equal("v.vladislavovich@alfa.com; a.aleksandrov@vtb.ru;", processor.GetCopy(email));
    }

    [Fact]
    public void IgnoresPartialDomainMatch()
    {
        var email = new Email { To = "petrov@fakealfa.com", Copy = "manager@gmail.com" };

        Assert.Equal("manager@gmail.com", processor.GetCopy(email));
    }

    [Fact]
    public void ProcessingTwiceGivesTheSameResult()
    {
        var email = new Email { To = "petrov@alfa.com", Copy = "manager@gmail.com" };

        email.Copy = processor.GetCopy(email);

        Assert.Equal("manager@gmail.com; v.vladislavovich@alfa.com;", email.Copy);
        Assert.Equal(email.Copy, processor.GetCopy(email));
    }

    [Fact]
    public void PreservesExistingDuplicates()
    {
        var email = new Email { To = "petrov@alfa.com", Copy = "manager@gmail.com; manager@gmail.com;" };

        Assert.Equal("manager@gmail.com; manager@gmail.com; v.vladislavovich@alfa.com;", processor.GetCopy(email));
    }
}
