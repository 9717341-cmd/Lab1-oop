using System.Text;
using Lab3_1.App.Mapping;
using Lab3_1.App.Services;
using Lab3_1.App.UI;
using Lab3_1.Storage;

namespace Lab3_1.App;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Composition root: тут збираються всі залежності (IoC)
        IRecordStorage storage = new TextFileRecordStorage(Path.Combine(AppContext.BaseDirectory, "people.txt"));

        PersonMapperRegistry mappers = new PersonMapperRegistry()
            .Register(new StudentMapper())
            .Register(new FootballPlayerMapper())
            .Register(new LawyerMapper());

        var repository = new PersonRepository(storage, mappers);
        new ConsoleMenu(repository, new StudentAnalytics()).Run();
    }
}
