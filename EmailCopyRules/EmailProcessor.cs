using System.Net.Mail;

namespace EmailCopyRules;

public class EmailProcessor
{
    private static readonly StringComparer AddressComparer = StringComparer.OrdinalIgnoreCase;
    private readonly DomainRule[] _rules;

    public EmailProcessor(DomainRule[] rules)
    {
        _rules = rules;
    }

    public string BuildCopyField(Email email)
    {
        var originalCopy = SplitAddresses(email.Copy);
        var recipients = SplitAddresses(email.To).Concat(originalCopy).ToHashSet(AddressComparer);
        var domains = GetDomains(recipients);
        var updatedCopy = originalCopy.ToList();

        foreach (var rule in _rules)
        {
            if (!domains.Contains(rule.Domain))
                continue;

            if (recipients.Overlaps(rule.Exceptions))
            {
                updatedCopy.RemoveAll(address => rule.CopyAddresses.Contains(address, AddressComparer));
                continue;
            }

            foreach (var address in rule.CopyAddresses)
            {
                if (!recipients.Contains(address))
                    updatedCopy.Add(address);
            }
        }

        if (updatedCopy.SequenceEqual(originalCopy))
            return email.Copy ?? "";

        return updatedCopy.Count switch
        {
            0 => "",
            1 => updatedCopy[0],
            _ => string.Join("; ", updatedCopy) + ";"
        };
    }

    private static string[] SplitAddresses(string? field)
    {
        const StringSplitOptions Options = StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries;
        return (field ?? "").Split(';', Options);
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
