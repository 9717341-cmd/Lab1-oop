using Lab3_1.App.Domain;
using Lab3_1.App.Services;

namespace Lab3_1.App.Mapping;

/// <summary>
/// Реєстр мапперів. Щоб додати новий тип особи, достатньо створити клас і його маппер
/// та зареєструвати маппер у Program — існуючий код не змінюється.
/// </summary>
public sealed class PersonMapperRegistry
{
    private IPersonMapper[] _mappers = Array.Empty<IPersonMapper>();

    public PersonMapperRegistry Register(IPersonMapper mapper)
    {
        _mappers = ArrayUtils.Append(_mappers, mapper ?? throw new ArgumentNullException(nameof(mapper)));
        return this;
    }

    public IPersonMapper ForPerson(Person person)
    {
        foreach (IPersonMapper mapper in _mappers)
        {
            if (mapper.CanMap(person))
                return mapper;
        }

        throw new NotSupportedException($"Немає маппера для типу {person.GetType().Name}.");
    }

    public IPersonMapper ForType(string typeName)
    {
        foreach (IPersonMapper mapper in _mappers)
        {
            if (string.Equals(mapper.TypeName, typeName, StringComparison.Ordinal))
                return mapper;
        }

        throw new NotSupportedException($"Невідомий тип даних у файлі: \"{typeName}\".");
    }
}
