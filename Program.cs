using Anserem.EmailProcessor.Application;
using Anserem.EmailProcessor.Domain;
using Anserem.EmailProcessor.Infrastructure;
using Anserem.EmailProcessor.Presentation;

return Run();

static int Run()
{
    try
    {
        var rulesPath = Path.Combine(AppContext.BaseDirectory, "Infrastructure", "domain-rules.json");
        var processor = new EmailProcessor(DomainRulesProvider.Load(rulesPath));

        Console.WriteLine("Введите адреса To через точку с запятой:");
        var to = EmailParser.Parse(Console.ReadLine());

        Console.WriteLine("Введите адреса Copy через точку с запятой:");
        var copy = EmailParser.Parse(Console.ReadLine());

        var message = new EmailMessage(null, to, copy, [], "", "");
        var result = processor.Process(message);

        Console.WriteLine($"To: {EmailFormatter.Format(result.To)}");
        Console.WriteLine($"Copy: {EmailFormatter.Format(result.Copy)}");
        return 0;
    }
    catch (FileNotFoundException ex)
    {
        Console.Error.WriteLine($"Файл конфигурации не найден: {ex.Message}");
        return 2;
    }
    catch (InvalidDataException ex)
    {
        Console.Error.WriteLine($"Некорректная конфигурация: {ex.Message}");
        return 3;
    }
    catch (ArgumentException ex)
    {
        Console.Error.WriteLine($"Некорректный ввод: {ex.Message}");
        return 1;
    }
}