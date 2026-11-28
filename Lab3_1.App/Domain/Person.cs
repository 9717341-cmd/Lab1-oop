using Lab3_1.App.Validation;

namespace Lab3_1.App.Domain;

/// <summary>
/// Базова абстракція для всіх осіб. Обов'язкові атрибути: FirstName, LastName.
/// Абстрактний клас, бо містить спільний стан і спільну поведінку (Study — самонавчання).
/// </summary>
public abstract class Person
{
    private string _firstName;
    private string _lastName;
    private int _knowledgeLevel;

    protected Person(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public string FirstName
    {
        get => _firstName;
        set
        {
            Validator.Ensure(Validator.IsValidName(value), nameof(FirstName), $"Некоректне ім'я: \"{value}\".");
            _firstName = value;
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            Validator.Ensure(Validator.IsValidName(value), nameof(LastName), $"Некоректне прізвище: \"{value}\".");
            _lastName = value;
        }
    }

    /// <summary>Рівень знань — змінюється діями Study().</summary>
    public int KnowledgeLevel
    {
        get => _knowledgeLevel;
        set
        {
            Validator.Ensure(value >= 0, nameof(KnowledgeLevel), "Рівень знань не може бути від'ємним.");
            _knowledgeLevel = value;
        }
    }

    /// <summary>Унікальний ідентифікатор особи (квиток, ліцензія тощо).</summary>
    public abstract string Id { get; }

    /// <summary>Самонавчання за замовчуванням (+1 до рівня знань).</summary>
    public virtual void Study() => KnowledgeLevel += 1;
}
