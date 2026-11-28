using System.Text.RegularExpressions;

namespace Lab3_1.App.Validation;

/// <summary>
/// Перевірка коректності даних регулярними виразами.
/// </summary>
public static class Validator
{
    private const string Upper = "A-ZА-ЯІЇЄҐ";
    private const string Lower = "a-zа-яіїєґ'’";

    // Ім'я/прізвище: з великої літери, допускається подвійне через дефіс (Анна-Марія)
    private static readonly Regex NameRegex =
        new($"^[{Upper}][{Lower}]+(-[{Upper}][{Lower}]+)?$", RegexOptions.Compiled);

    // Студентський квиток: 2 великі латинські літери + 6 цифр, напр. KB123456
    private static readonly Regex StudentIdRegex = new(@"^[A-Z]{2}\d{6}$", RegexOptions.Compiled);

    // Військовий квиток: 2 великі літери (кирилиця або латиниця) + 6 цифр, напр. АА123456
    private static readonly Regex MilitaryIdRegex = new($"^[{Upper}]{{2}}\\d{{6}}$", RegexOptions.Compiled);

    // Курс: 1..6
    private static readonly Regex CourseRegex = new(@"^[1-6]$", RegexOptions.Compiled);

    // Ліцензія футболіста: FP-123456
    private static readonly Regex PlayerLicenseRegex = new(@"^FP-\d{6}$", RegexOptions.Compiled);

    // Свідоцтво адвоката: UA + 5 цифр, напр. UA12345
    private static readonly Regex LawyerLicenseRegex = new(@"^UA\d{5}$", RegexOptions.Compiled);

    // Довільний короткий текст (команда, спеціалізація) без лапок
    private static readonly Regex TextRegex = new($"^[{Upper}{Lower}0-9\\- ]{{2,40}}$", RegexOptions.Compiled);

    public static bool IsValidName(string value) => Matches(NameRegex, value);
    public static bool IsValidStudentId(string value) => Matches(StudentIdRegex, value);
    public static bool IsValidMilitaryId(string value) => Matches(MilitaryIdRegex, value);
    public static bool IsValidCourse(string value) => Matches(CourseRegex, value);
    public static bool IsValidPlayerLicense(string value) => Matches(PlayerLicenseRegex, value);
    public static bool IsValidLawyerLicense(string value) => Matches(LawyerLicenseRegex, value);
    public static bool IsValidText(string value) => Matches(TextRegex, value);

    /// <summary>Кидає ArgumentException, якщо умова не виконана.</summary>
    public static void Ensure(bool condition, string paramName, string message)
    {
        if (!condition)
            throw new ArgumentException(message, paramName);
    }

    private static bool Matches(Regex regex, string value) => value != null && regex.IsMatch(value);
}
