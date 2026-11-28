using Lab3_1.App.Domain;
using Lab3_1.App.Services;
using Lab3_1.App.Validation;

namespace Lab3_1.App.UI;

/// <summary>
/// Уся взаємодія з користувачем через консоль. Методи предметної області
/// нічого не виводять — меню лише викликає їх і показує результат.
/// </summary>
public sealed class ConsoleMenu
{
    private readonly PersonRepository _repository;
    private readonly StudentAnalytics _analytics;

    public ConsoleMenu(PersonRepository repository, StudentAnalytics analytics)
    {
        _repository = repository;
        _analytics = analytics;
    }

    public void Run()
    {
        while (true)
        {
            PrintMainMenu();
            string choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            if (choice == "0")
                return;

            try
            {
                Execute(choice);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException
                                           or FormatException or NotSupportedException or IOException)
            {
                WriteColored($"Помилка: {ex.Message}", ConsoleColor.Red);
            }

            Console.WriteLine();
        }
    }

    private static void PrintMainMenu()
    {
        Console.WriteLine("=========== Лабораторна 3.1 (варіант 4) ===========");
        Console.WriteLine("1. Показати всіх осіб з файлу");
        Console.WriteLine("2. Додати студента");
        Console.WriteLine("3. Додати футболіста");
        Console.WriteLine("4. Додати юриста");
        Console.WriteLine("5. Видалити особу за ідентифікатором");
        Console.WriteLine("6. Пошук за прізвищем");
        Console.WriteLine("7. Пошук за ідентифікатором");
        Console.WriteLine("8. Студенти 5-го курсу, які служили в армії");
        Console.WriteLine("9. Виконати дію з особою (навчання, переведення, вірш ...)");
        Console.WriteLine("0. Вихід");
        Console.Write("Ваш вибір: ");
    }

    private void Execute(string choice)
    {
        switch (choice)
        {
            case "1": PrintPeople(_repository.GetAll()); break;
            case "2": _repository.Add(ReadStudent()); WriteColored("Студента додано.", ConsoleColor.Green); break;
            case "3": _repository.Add(ReadFootballPlayer()); WriteColored("Футболіста додано.", ConsoleColor.Green); break;
            case "4": _repository.Add(ReadLawyer()); WriteColored("Юриста додано.", ConsoleColor.Green); break;
            case "5": RemovePerson(); break;
            case "6": PrintPeople(_repository.FindByLastName(ReadValue("Прізвище: ", Validator.IsValidName))); break;
            case "7": FindById(); break;
            case "8": ShowFifthCourseVeterans(); break;
            case "9": PerformAction(); break;
            default: WriteColored("Невідомий пункт меню.", ConsoleColor.Yellow); break;
        }
    }

    // ---------------- Введення (поелементно) ----------------

    private static Student ReadStudent()
    {
        string firstName = ReadValue("Ім'я: ", Validator.IsValidName);
        string lastName = ReadValue("Прізвище: ", Validator.IsValidName);
        int course = int.Parse(ReadValue("Курс (1-6): ", Validator.IsValidCourse));
        string studentId = ReadValue("Студентський квиток (KB123456): ", Validator.IsValidStudentId);
        bool served = ReadYesNo("Служив в армії? (y/n): ");
        string militaryId = served
            ? ReadValue("Номер військового квитка (АА123456): ", Validator.IsValidMilitaryId)
            : null;

        var student = new Student(firstName, lastName, course, studentId);
        student.SetMilitaryService(served, militaryId);
        return student;
    }

    private static FootballPlayer ReadFootballPlayer()
    {
        string firstName = ReadValue("Ім'я: ", Validator.IsValidName);
        string lastName = ReadValue("Прізвище: ", Validator.IsValidName);
        string license = ReadValue("Ліцензія гравця (FP-123456): ", Validator.IsValidPlayerLicense);
        string team = ReadOptional("Команда (Enter — пропустити): ", Validator.IsValidText);
        return new FootballPlayer(firstName, lastName, license) { Team = team };
    }

    private static Lawyer ReadLawyer()
    {
        string firstName = ReadValue("Ім'я: ", Validator.IsValidName);
        string lastName = ReadValue("Прізвище: ", Validator.IsValidName);
        string license = ReadValue("Свідоцтво адвоката (UA12345): ", Validator.IsValidLawyerLicense);
        string specialization = ReadOptional("Спеціалізація (Enter — пропустити): ", Validator.IsValidText);
        return new Lawyer(firstName, lastName, license) { Specialization = specialization };
    }

    /// <summary>Читає значення, доки воно не пройде перевірку регулярним виразом.</summary>
    private static string ReadValue(string prompt, Func<string, bool> isValid)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine()?.Trim();
            if (isValid(value))
                return value;

            WriteColored("Некоректне значення, спробуйте ще раз.", ConsoleColor.Yellow);
        }
    }

    private static string ReadOptional(string prompt, Func<string, bool> isValid)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(value))
                return null;
            if (isValid(value))
                return value;

            WriteColored("Некоректне значення, спробуйте ще раз.", ConsoleColor.Yellow);
        }
    }

    private static bool ReadYesNo(string prompt)
    {
        string answer = ReadValue(prompt, v => v is "y" or "n" or "т" or "н");
        return answer is "y" or "т";
    }

    // ---------------- Операції ----------------

    private void RemovePerson()
    {
        string id = ReadValue("Ідентифікатор: ", v => !string.IsNullOrWhiteSpace(v));
        bool removed = _repository.RemoveById(id);
        WriteColored(removed ? "Запис видалено." : "Запис не знайдено.", removed ? ConsoleColor.Green : ConsoleColor.Yellow);
    }

    private void FindById()
    {
        string id = ReadValue("Ідентифікатор: ", v => !string.IsNullOrWhiteSpace(v));
        Person person = _repository.FindById(id);
        if (person == null)
            WriteColored("Не знайдено.", ConsoleColor.Yellow);
        else
            PrintPerson(person);
    }

    private void ShowFifthCourseVeterans()
    {
        Student[] veterans = _analytics.GetArmyVeteransOfFifthCourse(_repository.GetAll());
        Console.WriteLine($"Кількість студентів {StudentAnalytics.TargetCourse}-го курсу, які служили в армії: {veterans.Length}");
        PrintPeople(veterans);
    }

    private void PerformAction()
    {
        string id = ReadValue("Ідентифікатор особи: ", v => !string.IsNullOrWhiteSpace(v));
        Person person = _repository.FindById(id);
        if (person == null)
        {
            WriteColored("Не знайдено.", ConsoleColor.Yellow);
            return;
        }

        Console.WriteLine("1. Навчатися (Study)");
        if (person is Student) Console.WriteLine("2. Перевести на наступний курс");
        if (person is IPoemReciter) Console.WriteLine("3. Продекламувати вірш");
        if (person is FootballPlayer) Console.WriteLine("4. Зіграти матч");
        if (person is Lawyer) Console.WriteLine("5. Виграти справу");
        Console.Write("Дія: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1": person.Study(); break;
            case "2" when person is Student student: student.TransferToNextCourse(); break;
            case "3" when person is IPoemReciter reciter: reciter.RecitePoem(ReadValue("Назва вірша: ", v => !string.IsNullOrWhiteSpace(v) && !v.Contains('"'))); break;
            case "4" when person is FootballPlayer player: player.PlayMatch(int.Parse(ReadValue("Забито голів: ", v => int.TryParse(v, out int g) && g >= 0))); break;
            case "5" when person is Lawyer lawyer: lawyer.WinCase(); break;
            default: WriteColored("Дія недоступна.", ConsoleColor.Yellow); return;
        }

        _repository.Update(person);
        WriteColored("Дію виконано, стан збережено у файл:", ConsoleColor.Green);
        PrintPerson(person);
    }

    // ---------------- Виведення (поелементно) ----------------

    private static void PrintPeople(Person[] people)
    {
        if (people.Length == 0)
        {
            Console.WriteLine("(записів немає)");
            return;
        }

        foreach (Person person in people)
            PrintPerson(person);
    }

    private static void PrintPerson(Person person)
    {
        Console.WriteLine($"--- {person.GetType().Name} [{person.Id}] ---");
        Console.WriteLine($"  Ім'я:           {person.FirstName}");
        Console.WriteLine($"  Прізвище:       {person.LastName}");
        Console.WriteLine($"  Рівень знань:   {person.KnowledgeLevel}");

        switch (person)
        {
            case Student s:
                Console.WriteLine($"  Курс:           {s.Course}");
                Console.WriteLine($"  Студ. квиток:   {s.StudentId}");
                Console.WriteLine($"  Служив в армії: {(s.ServedInArmy ? "так" : "ні")}");
                if (s.ServedInArmy)
                    Console.WriteLine($"  Військ. квиток: {s.MilitaryId}");
                break;
            case FootballPlayer f:
                Console.WriteLine($"  Ліцензія:       {f.License}");
                Console.WriteLine($"  Команда:        {f.Team}");
                Console.WriteLine($"  Матчів / голів: {f.MatchesPlayed} / {f.Goals}");
                break;
            case Lawyer l:
                Console.WriteLine($"  Свідоцтво:      {l.LicenseNumber}");
                Console.WriteLine($"  Спеціалізація:  {l.Specialization}");
                Console.WriteLine($"  Виграно справ:  {l.CasesWon}");
                break;
        }

        if (person is IPoemReciter reciter)
            Console.WriteLine($"  Віршів прочитано: {reciter.RecitedPoemsCount}");
    }

    private static void WriteColored(string message, ConsoleColor color)
    {
        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = previous;
    }
}
