using System.Text;
using EmailCopyRules;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var processor = new EmailProcessor(DomainRule.DefaultRules);

Console.WriteLine("Разделяйте адреса точкой с запятой. Пустое поле можно пропустить клавишей Enter.");
Console.WriteLine("Для выхода введите /exit в поле To.");

while (true)
{
    Console.WriteLine();
    Console.Write("Кому (To): ");
    var to = Console.ReadLine();
    if (to is null || to.Trim().Equals("/exit", StringComparison.OrdinalIgnoreCase))
        break;

    Console.Write("Копия (Copy): ");
    var copy = Console.ReadLine();
    if (copy is null)
        break;

    var email = new Email { To = to, Copy = copy };
    email.Copy = processor.GetCopy(email);

    Console.WriteLine();
    Console.WriteLine("Результат:");
    Console.WriteLine($"To: {email.To}");
    Console.WriteLine($"Copy: {email.Copy}");
}
