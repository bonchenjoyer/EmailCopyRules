# EmailCopyRules

Консольное приложение на C# формирует поле `Copy` по доменам получателей из `To` и `Copy`.

## Запуск

Нужен .NET 10 SDK. Обе команды выполняются из корня проекта.

- Приложение — `dotnet run --project EmailCopyRules`
- Тесты — `dotnet test`

## Пример

```text
Кому (To): petrov@alfa.com; i.ivanov@tbank.ru;
Копия (Copy): manager@gmail.com; t.tbankovich@tbank.ru;

Результат:
To: petrov@alfa.com; i.ivanov@tbank.ru;
Copy: manager@gmail.com; v.vladislavovich@alfa.com;
```

Для каждого домена действует отдельное [правило](EmailCopyRules/DomainRule.cs). Если в `To` или `Copy` есть адрес из списка исключений, программа удаляет из `Copy` адреса подстановки этого домена.

- Домены должны совпадать целиком. Адреса сравниваются без учёта регистра.
- Адреса из `To` и `Copy` повторно не добавляются. Исходные дубликаты сохраняются.
- Если состав `Copy` не изменился, исходная строка сохраняется. Для нового списка из нескольких адресов используется формат `a@mail.ru; b@mail.ru;`.
