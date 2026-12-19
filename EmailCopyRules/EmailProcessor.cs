using System.Net.Mail;

namespace EmailCopyRules;

public class EmailProcessor
{
    private static readonly StringComparer AddressComparer = StringComparer.OrdinalIgnoreCase;
    private readonly DomainRule[] rules;

    public EmailProcessor(DomainRule[] rules)
    {
        this.rules = rules;
    }

    public string GetCopy(Email email)
    {
        var originalCopy = SplitAddresses(email.Copy);
        var recipients = SplitAddresses(email.To).Concat(originalCopy).ToHashSet(AddressComparer);
        var domains = GetDomains(recipients);
        var copy = originalCopy.ToList();

        foreach (var rule in rules)
        {
            if (!domains.Contains(rule.Domain))
                continue;

            if (rule.Exceptions.Any(recipients.Contains))
            {
                copy.RemoveAll(address => rule.CopyAddresses.Contains(address, AddressComparer));
                continue;
            }

            foreach (var address in rule.CopyAddresses)
            {
                if (!recipients.Contains(address))
                    copy.Add(address);
            }
        }

        if (copy.SequenceEqual(originalCopy))
            return email.Copy ?? "";

        return copy.Count switch
        {
            0 => "",
            1 => copy[0],
            _ => string.Join("; ", copy) + ";"
        };
    }

    private static string[] SplitAddresses(string? field)
    {
        return (field ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    private static HashSet<string> GetDomains(IEnumerable<string> addresses)
    {
        var domains = new HashSet<string>(AddressComparer);
        foreach (var address in addresses)
        {
            if (MailAddress.TryCreate(address, out var mailbox) && mailbox.Address == address)
                domains.Add(mailbox.Host);
        }

        return domains;
    }
}
