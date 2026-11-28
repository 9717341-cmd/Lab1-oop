using Lab3_1.App.Validation;

namespace Lab3_1.App.Domain;

/// <summary>
/// Студент (варіант 4): прізвище, ім'я, курс, студентський квиток,
/// служба в армії, для тих, хто служив, — номер військового квитка.
/// </summary>
public class Student : Person, IPoemReciter
{
    public const int MinCourse = 1;
    public const int MaxCourse = 6;

    private readonly PoemRecitationSkill _poems = new();
    private int _course;
    private string _studentId;

    public Student(string firstName, string lastName, int course, string studentId)
        : base(firstName, lastName)
    {
        Course = course;
        StudentId = studentId;
    }

    public int Course
    {
        get => _course;
        set
        {
            Validator.Ensure(value is >= MinCourse and <= MaxCourse, nameof(Course),
                $"Курс має бути від {MinCourse} до {MaxCourse}.");
            _course = value;
        }
    }

    /// <summary>Студентський квиток — обов'язковий атрибут і унікальний ідентифікатор.</summary>
    public string StudentId
    {
        get => _studentId;
        private set
        {
            Validator.Ensure(Validator.IsValidStudentId(value), nameof(StudentId),
                $"Некоректний студентський квиток: \"{value}\" (формат KB123456).");
            _studentId = value;
        }
    }

    public bool ServedInArmy { get; private set; }

    /// <summary>Номер військового квитка — лише для тих, хто служив.</summary>
    public string MilitaryId { get; private set; }

    public override string Id => StudentId;

    public int RecitedPoemsCount
    {
        get => _poems.RecitedCount;
        set => _poems.RecitedCount = value;
    }

    public string LastRecitedPoem => _poems.LastPoem;

    /// <summary>Встановлює дані про службу в армії, перевіряючи їх узгодженість.</summary>
    public void SetMilitaryService(bool servedInArmy, string militaryId)
    {
        if (servedInArmy)
        {
            Validator.Ensure(Validator.IsValidMilitaryId(militaryId), nameof(militaryId),
                $"Некоректний номер військового квитка: \"{militaryId}\" (формат АА123456).");
            MilitaryId = militaryId;
        }
        else
        {
            MilitaryId = null;
        }

        ServedInArmy = servedInArmy;
    }

    /// <summary>Переведення на наступний курс (змінює стан об'єкта).</summary>
    public void TransferToNextCourse()
    {
        if (Course >= MaxCourse)
            throw new InvalidOperationException($"Студент уже на останньому ({MaxCourse}-му) курсі.");

        Course++;
    }

    /// <summary>Навчання у ВУЗі ефективніше за самонавчання.</summary>
    public override void Study() => KnowledgeLevel += 2;

    public void RecitePoem(string title) => _poems.Recite(title);
}
