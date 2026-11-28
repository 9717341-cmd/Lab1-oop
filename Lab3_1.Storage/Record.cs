namespace Lab3_1.Storage;

/// <summary>
/// Один атрибут запису у файлі: "назва": "значення".
/// </summary>
public sealed class Field
{
    public Field(string name, string value)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Назва атрибута не може бути порожньою.", nameof(name));

        Name = name;
        Value = value ?? string.Empty;
    }

    public string Name { get; }
    public string Value { get; }
}

/// <summary>
/// Запис у файлі у форматі:
/// ТипДаних НазваОб'єкту
/// { "атрибут1": "значення1",
/// "атрибут2": "значення2"};
/// Сховище нічого не знає про бізнес-сутності — лише про записи.
/// </summary>
public sealed class Record
{
    public Record(string typeName, string objectName, Field[] fields)
    {
        if (string.IsNullOrWhiteSpace(typeName))
            throw new ArgumentException("Тип запису не може бути порожнім.", nameof(typeName));
        if (string.IsNullOrWhiteSpace(objectName))
            throw new ArgumentException("Назва об'єкта не може бути порожньою.", nameof(objectName));

        TypeName = typeName;
        ObjectName = objectName;
        Fields = fields ?? Array.Empty<Field>();
    }

    public string TypeName { get; }
    public string ObjectName { get; }
    public Field[] Fields { get; }

    /// <summary>Повертає значення атрибута або null, якщо його немає.</summary>
    public string GetValue(string fieldName)
    {
        foreach (Field item in Fields)
        {
            if (string.Equals(item.Name, fieldName, StringComparison.OrdinalIgnoreCase))
                return item.Value;
        }

        return null;
    }
}
