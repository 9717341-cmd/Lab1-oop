# Лабораторна 3.1 — діаграма класів (варіант 4)

Діаграма у форматі Mermaid. Її показують GitHub, VS Code (з розширенням Markdown Preview Mermaid) і https://mermaid.live.

```mermaid
classDiagram
    direction LR

    class Person {
        <<abstract>>
        +string FirstName
        +string LastName
        +int KnowledgeLevel
        +string Id*
        +Study() void
    }

    class IPoemReciter {
        <<interface>>
        +int RecitedPoemsCount
        +string LastRecitedPoem
        +RecitePoem(title) void
    }

    class PoemRecitationSkill {
        +int RecitedCount
        +string LastPoem
        +Recite(title) void
    }

    class Student {
        +int Course
        +string StudentId
        +bool ServedInArmy
        +string MilitaryId
        +SetMilitaryService(served, id) void
        +TransferToNextCourse() void
        +Study() void
    }

    class FootballPlayer {
        +string License
        +string Team
        +int MatchesPlayed
        +int Goals
        +PlayMatch(goals) void
    }

    class Lawyer {
        +string LicenseNumber
        +string Specialization
        +int CasesWon
        +WinCase() void
    }

    Person <|-- Student
    Person <|-- FootballPlayer
    Person <|-- Lawyer
    IPoemReciter <|.. Student
    IPoemReciter <|.. Lawyer
    Student *-- PoemRecitationSkill
    Lawyer *-- PoemRecitationSkill

    class IPersonMapper {
        <<interface>>
        +string TypeName
        +CanMap(Person) bool
        +ToRecord(Person) Record
        +FromRecord(Record) Person
    }
    class PersonMapper~T~ {
        <<abstract>>
        #GetSpecificFields(T) Field[]
        #Create(Record) T
    }
    IPersonMapper <|.. PersonMapper~T~
    PersonMapper~T~ <|-- StudentMapper
    PersonMapper~T~ <|-- FootballPlayerMapper
    PersonMapper~T~ <|-- LawyerMapper

    class PersonMapperRegistry {
        +Register(IPersonMapper) PersonMapperRegistry
        +ForPerson(Person) IPersonMapper
        +ForType(string) IPersonMapper
    }
    PersonMapperRegistry o-- IPersonMapper

    class PersonRepository {
        +GetAll() Person[]
        +Add(Person) void
        +Update(Person) void
        +RemoveById(id) bool
        +FindById(id) Person
        +FindByLastName(name) Person[]
    }
    class StudentAnalytics {
        +GetArmyVeteransOfFifthCourse(Person[]) Student[]
    }
    class ConsoleMenu {
        +Run() void
    }

    namespace Lab3_1_Storage {
        class IRecordStorage {
            <<interface>>
            +ReadAll() Record[]
            +WriteAll(Record[]) void
            +Append(Record) void
        }
        class TextFileRecordStorage
        class Record {
            +string TypeName
            +string ObjectName
            +Field[] Fields
            +GetValue(name) string
        }
        class Field {
            +string Name
            +string Value
        }
    }

    IRecordStorage <|.. TextFileRecordStorage
    Record *-- Field
    PersonRepository --> IRecordStorage
    PersonRepository --> PersonMapperRegistry
    ConsoleMenu --> PersonRepository
    ConsoleMenu --> StudentAnalytics
    StudentAnalytics ..> Student
```

## Принципи проєктування

- **Абстракції.** `Person` — абстрактний клас: у ньому спільний стан і поведінка за замовчуванням (`Study()` — самонавчання). `IPoemReciter` — інтерфейс для уміння, яке можуть мати класи, ніяк не пов'язані між собою (студент, юрист).
- **Composition over inheritance.** Логіка уміння «декламувати вірші» живе в `PoemRecitationSkill`. Студент і юрист не мають спільного предка для цього уміння, а містять (композиція) цей об'єкт.
- **Loose coupling / high cohesion.** Сутності не знають про файли. Сховище (`Lab3_1.Storage`) не знає про сутності й консоль. Маппери відповідають лише за перетворення сутність ↔ запис. Меню відповідає лише за консоль.
- **IoC.** `PersonRepository` залежить від `IRecordStorage`, а всі залежності створюються в одному місці (`Program.Main`).
- **Розширюваність.** Щоб додати новий тип особи, треба створити клас і його маппер і додати один рядок `Register(...)`. Існуючі класи змінювати не потрібно.
- **Один файл-джерело даних.** Записи всіх типів зберігаються в одному файлі `people.txt`.
