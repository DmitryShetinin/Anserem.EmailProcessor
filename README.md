# Anserem.EmailProcessor

Консольное приложение на **.NET 8**, реализующее бизнес-правило подстановки и фильтрации адресов в поле **Copy** email-сообщения.

Тестовое задание для компании **Anserem** на позицию «Разработчик .NET & JS».

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-12-239120?style=flat-square&logo=csharp&logoColor=white)
![xUnit](https://img.shields.io/badge/xUnit-tests-512BD4?style=flat-square)
![License](https://img.shields.io/badge/license-MIT-green?style=flat-square)

---

## Задача

Email-сообщение состоит из полей: **From, To, Copy, BlindCopy, Title, Body**.

Существует список доменов, подпадающих под бизнес-правило. Для каждого домена заданы:

- **список адресов для подстановки** — что добавлять в **Copy**;
- **список исключений** — при наличии такого адреса подстановка не выполняется, а уже присутствующие в **Copy** адреса для подстановки удаляются.

**Логика:**

1. Если в **To** или **Copy** есть хотя бы один адрес, принадлежащий домену из правил — правило для этого домена активируется.
2. Если среди **To** или **Copy** присутствует адрес из списка исключений этого домена — подстановка не выполняется, а все адреса для подстановки, уже находящиеся в **Copy**, удаляются.
3. Иначе — адреса для подстановки добавляются в **Copy**.
4. Уже присутствующие адреса не дублируются.
5. Поле **To** никогда не изменяется.

### Примеры

**Добавление адреса для домена `alfa.com`:**

```
To:   q.qweshnikov@batut.com; w.petrov@alfa.com
Copy: f.patit@buisness.com

→ Copy: f.patit@buisness.com; v.vladislavovich@alfa.com;
```

**Исключение найдено — подстановка не выполняется:**

```
To:   t.kogni@acl.com
Copy: i.ivanov@tbank.ru

→ Copy: i.ivanov@tbank.ru
```

**Исключение найдено — ранее подставленные адреса удаляются:**

```
To:   t.kogni@acl.com; i.ivanov@tbank.ru
Copy: e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru

→ Copy: e.gras@tbank.ru
```

**Нет совпадений — изменений нет:**

```
To:   z.xcy@email.com
Copy: p.rivet@email.com

→ Copy: p.rivet@email.com
```

---

## Архитектура

Проект разделён на слои по принципам **Clean Architecture**. Домен не зависит от инфраструктуры, прикладной слой работает через доменные модели, инфраструктура и presentation — по краям.

## Архитектура приложения
![Архитектура AnkiWebParser](docs/images/architecture.png)

### Ключевые решения

**`EmailAddress` как value object.** Инкапсулирует валидацию, сравнение (регистронезависимое) и извлечение домена. Никогда не хранит «сырую» строку — только валидный адрес.

**`ImmutableArray` в доменных моделях.** `EmailMessage` и `DomainRule` используют `ImmutableArray<EmailAddress>` — иммутабельность коллекций гарантирована на уровне типа, consumer не сможет мутировать сообщение через переданный список.

**Правила — данные, не код.** Домены, исключения и адреса для подстановки хранятся в `Infrastructure/domain-rules.json` и загружаются на старте. Расширение правил не требует изменения кода.

**Снапшот получателей.** `EmailProcessor` фиксирует `recipients = To ∪ Copy` до применения правил. Одно правило не может активировать другое через добавленные адреса — правила применяются независимо.

**Валидация конфигурации с явными ошибками.** `DomainRulesProvider` бросает `InvalidDataException` с контекстом (`путь к файлу`, `домен`, `адрес`), а не молча создаёт «битое» правило.

---

## Структура проекта

```
Anserem.EmailProcessor/
├── Anserem.EmailProcessor.csproj
├── README.md
├── Program.cs                        
│
├── Domain/
│   ├── EmailAddress.cs               
│   ├── EmailMessage.cs               
│   └── DomainRule.cs                 
│
├── Application/
│   └── EmailProcessor.cs             
│
├── Infrastructure/
│   ├── domain-rules.json             
│   └── DomainRulesProvider.cs        
│
├── Presentation/
│   ├── EmailParser.cs                
│   └── EmailFormatter.cs             
│
└── Tests/
    ├── Anserem.EmailProcessor.Tests.csproj
    ├── EmailAddressTests.cs           
    ├── EmailParserTests.cs            
    ├── EmailProcessorTests.cs         
    └── DomainRulesProviderTests.cs    
```

---

## Конфигурация

Правила хранятся в [`Infrastructure/domain-rules.json`](Infrastructure/domain-rules.json) и копируются в `bin/` при сборке (`CopyToOutputDirectory=PreserveNewest`).

```json
[
  {
    "domain": "tbank.ru",
    "excludedAddresses": ["i.ivanov@tbank.ru"],
    "replacementAddresses": ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"]
  },
  {
    "domain": "alfa.com",
    "excludedAddresses": ["s.sergeev@alfa.com", "a.andreev@alfa.com"],
    "replacementAddresses": ["v.vladislavovich@alfa.com"]
  },
  {
    "domain": "vtb.ru",
    "excludedAddresses": [],
    "replacementAddresses": ["a.aleksandrov@vtb.ru"]
  }
]
```

### Валидация конфигурации

`DomainRulesProvider.Load` проверяет и бросает `InvalidDataException`, если:

- файл не существует (`FileNotFoundException`);
- JSON не парсится;
- массив правил пустой (`[]` или `null`);
- домен пустой или whitespace;
- адрес в `excludedAddresses` / `replacementAddresses` невалиден;
- домен встречается дважды (регистронезависимо).

---

## Запуск

### Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Сборка, тесты и запуск — одной командой

```bash
dotnet build && dotnet test && dotnet run --project Anserem.EmailProcessor.csproj
```

### Или по шагам

```bash
# из корня репозитория

# собрать всё решение (основной проект + тестовый)
dotnet build

# прогнать тесты
dotnet test

# запустить утилиту
dotnet run --project Anserem.EmailProcessor.csproj
```

> `--project` обязателен, потому что в решении два проекта (основной и тестовый) — без него `dotnet run` не поймёт, что запускать.
> Альтернатива: `cd Anserem.EmailProcessor && dotnet run` (из папки основного проекта).

Утилита последовательно запросит адреса **To** и **Copy** (разделитель — `;`) и выведет результат.

```
Введите адреса To через точку с запятой:
q.qweshnikov@batut.com; w.petrov@alfa.com
Введите адреса Copy через точку с запятой:
f.patit@buisness.com

To: q.qweshnikov@batut.com; w.petrov@alfa.com;
Copy: f.patit@buisness.com; v.vladislavovich@alfa.com;
```


### Обработка ошибок

`Program.cs` перехватывает исключения и возвращает осмысленный код:

| Ситуация | Exit code | Сообщение |
|----------|-----------|-----------|
| Успех | `0` | — |
| Некорректный ввод (адрес, регистр) | `1` | `Некорректный ввод: ...` |
| Файл конфигурации не найден | `2` | `Файл конфигурации не найден: ...` |
| Невалидная конфигурация | `3` | `Некорректная конфигурация: ...` |

Стектрейсы наружу не выходят — только сообщение в `stderr`.

---

## Тесты

Покрытие — `xUnit`, 30 тестов в 4 файлах.

```bash
dotnet test Tests/Anserem.EmailProcessor.Tests.csproj
```

| Файл | Что покрыто |
|------|-------------|
| `EmailProcessorTests.cs` | Все 4 сценария из ТЗ + 7 граничных кейсов: регистронезависимость, `tbank.ru` vs `not-tbank.ru`, дедупликация, exclusion в `To` и `Copy`, неизменность остальных полей, независимая обработка нескольких доменов |
| `EmailParserTests.cs` | Парсинг списка, пустой ввод, обработка невалидного адреса, форматирование одного/нескольких/пустого списка |
| `EmailAddressTests.cs` | Валидация адресов (валидные, невалидные, display name, множественные `@`), извлечение домена, регистронезависимое сравнение |
| `DomainRulesProviderTests.cs` | Отсутствующий файл, пустой массив, `null`, битый JSON, пустой домен, дубликаты домена, невалидный email в конфиге, успешный парсинг |

Особое внимание уделено **неочевидным кейсам**:

- адрес-исключение сам активирует правило (он тоже принадлежит домену) — проверено тестом `Exclusion_in_to_prevents_addition`;
- исключение в одном домене не блокирует подстановку для другого — `Exclusion_for_one_domain_does_not_block_another`;
- адрес для подстановки, уже находящийся в `To`, не копируется в `Copy` — `Existing_replacement_is_not_duplicated_and_to_address_is_not_copied`;
- присутствие адреса для подстановки в `Copy` активирует правило — `Replacement_in_copy_activates_rule_and_other_replacements_are_added`.

---

## Технологический стек

<div align="left"> <img src="https://skillicons.dev/icons?i=cs,dotnet,git,linux,github" height="40" alt="C#, .NET, Git, Linux, GitHub" /> </div>


## Лицензия

MIT. Проект создан как тестовое задание для Anserem.
