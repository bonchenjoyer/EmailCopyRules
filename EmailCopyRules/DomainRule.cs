namespace EmailCopyRules;

public record DomainRule(string Domain, string[] Exceptions, string[] CopyAddresses)
{
    public static DomainRule[] DefaultRules =>
    [
        new("tbank.ru",
            ["i.ivanov@tbank.ru"],
            ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"]),
        new("alfa.com",
            ["s.sergeev@alfa.com", "a.andreev@alfa.com"],
            ["v.vladislavovich@alfa.com"]),
        new("vtb.ru", [], ["a.aleksandrov@vtb.ru"])
    ];
}
