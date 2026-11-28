using System.Globalization;
using Lab3_1.App.Domain;
using Lab3_1.App.Services;
using Lab3_1.Storage;

namespace Lab3_1.App.Mapping;

/// <summary>
/// Перетворення особи на запис файлу і навпаки. Завдяки цій абстракції
/// бізнес-сутності не містять жодного коду роботи з файлами.
/// </summary>
public interface IPersonMapper
{
    string TypeName { get; }
    bool CanMap(Person person);
    Record ToRecord(Person person);
    Person FromRecord(Record record);
}

/// <summary>
/// Спільна частина всіх мапперів: атрибути Person. Нащадки описують лише специфічні поля.
/// </summary>
public abstract class PersonMapper<T> : IPersonMapper where T : Person
{
    public abstract string TypeName { get; }

    public bool CanMap(Person person) => person is T;

    public Record ToRecord(Person person)
    {
        var typed = (T)person;
        Field[] common =
        {
            new("firstname", typed.FirstName),
            new("lastname", typed.LastName),
            new("knowledgeLevel", ToText(typed.KnowledgeLevel))
        };

        return new Record(TypeName, typed.FirstName + typed.LastName,
            ArrayUtils.Concat(common, GetSpecificFields(typed)));
    }

    public Person FromRecord(Record record)
    {
        T person = Create(record);
        person.KnowledgeLevel = ReadInt(record, "knowledgeLevel", 0);
        return person;
    }

    protected abstract Field[] GetSpecificFields(T person);

    protected abstract T Create(Record record);

    protected static string Required(Record record, string fieldName)
    {
        string value = record.GetValue(fieldName);
        if (string.IsNullOrEmpty(value))
            throw new FormatException($"У записі {record.ObjectName} відсутній обов'язковий атрибут \"{fieldName}\".");
        return value;
    }

    protected static int ReadInt(Record record, string fieldName, int defaultValue)
    {
        string value = record.GetValue(fieldName);
        return string.IsNullOrEmpty(value) ? defaultValue : int.Parse(value, CultureInfo.InvariantCulture);
    }

    protected static string ToText(int value) => value.ToString(CultureInfo.InvariantCulture);
}
