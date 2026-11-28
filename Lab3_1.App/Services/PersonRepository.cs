using Lab3_1.App.Domain;
using Lab3_1.App.Mapping;
using Lab3_1.Storage;

namespace Lab3_1.App.Services;

/// <summary>
/// «База даних» осіб: додавання, отримання, видалення, оновлення та пошук.
/// Залежить від абстракції IRecordStorage, а не від конкретного файлу (IoC).
/// </summary>
public sealed class PersonRepository
{
    private readonly IRecordStorage _storage;
    private readonly PersonMapperRegistry _mappers;

    public PersonRepository(IRecordStorage storage, PersonMapperRegistry mappers)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        _mappers = mappers ?? throw new ArgumentNullException(nameof(mappers));
    }

    public Person[] GetAll()
    {
        Record[] records = _storage.ReadAll();
        var people = new Person[records.Length];
        for (int i = 0; i < records.Length; i++)
            people[i] = _mappers.ForType(records[i].TypeName).FromRecord(records[i]);
        return people;
    }

    public void Add(Person person)
    {
        if (person == null)
            throw new ArgumentNullException(nameof(person));
        if (FindById(person.Id) != null)
            throw new InvalidOperationException($"Особа з ідентифікатором {person.Id} вже існує.");

        _storage.Append(_mappers.ForPerson(person).ToRecord(person));
    }

    public void Update(Person person)
    {
        Person[] all = GetAll();
        bool found = false;
        for (int i = 0; i < all.Length; i++)
        {
            if (all[i].Id == person.Id)
            {
                all[i] = person;
                found = true;
            }
        }

        if (!found)
            throw new InvalidOperationException($"Особу з ідентифікатором {person.Id} не знайдено.");

        SaveAll(all);
    }

    public bool RemoveById(string id)
    {
        Person[] all = GetAll();
        Person[] rest = ArrayUtils.Where(all, p => p.Id != id);
        if (rest.Length == all.Length)
            return false;

        SaveAll(rest);
        return true;
    }

    public Person FindById(string id)
    {
        foreach (Person person in GetAll())
        {
            if (person.Id == id)
                return person;
        }

        return null;
    }

    public Person[] FindByLastName(string lastName) =>
        ArrayUtils.Where(GetAll(), p => string.Equals(p.LastName, lastName, StringComparison.OrdinalIgnoreCase));

    private void SaveAll(Person[] people)
    {
        var records = new Record[people.Length];
        for (int i = 0; i < people.Length; i++)
            records[i] = _mappers.ForPerson(people[i]).ToRecord(people[i]);
        _storage.WriteAll(records);
    }
}
