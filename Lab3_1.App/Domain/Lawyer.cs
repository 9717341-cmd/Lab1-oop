using Lab3_1.App.Validation;

namespace Lab3_1.App.Domain;

/// <summary>
/// Юрист: свідоцтво адвоката (обов'язкове, унікальне), спеціалізація (необов'язкова),
/// кількість виграних справ. Також уміє декламувати вірші — та сама поведінка,
/// що й у студента, підключена через інтерфейс IPoemReciter і композицію.
/// </summary>
public class Lawyer : Person, IPoemReciter
{
    public const string DefaultSpecialization = "Загальна практика";

    private readonly PoemRecitationSkill _poems = new();
    private string _licenseNumber;
    private string _specialization = DefaultSpecialization;
    private int _casesWon;

    public Lawyer(string firstName, string lastName, string licenseNumber)
        : base(firstName, lastName)
    {
        LicenseNumber = licenseNumber;
    }

    public string LicenseNumber
    {
        get => _licenseNumber;
        private set
        {
            Validator.Ensure(Validator.IsValidLawyerLicense(value), nameof(LicenseNumber),
                $"Некоректний номер свідоцтва: \"{value}\" (формат UA12345).");
            _licenseNumber = value;
        }
    }

    public string Specialization
    {
        get => _specialization;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _specialization = DefaultSpecialization;
                return;
            }

            Validator.Ensure(Validator.IsValidText(value), nameof(Specialization),
                $"Некоректна спеціалізація: \"{value}\".");
            _specialization = value;
        }
    }

    public int CasesWon
    {
        get => _casesWon;
        set
        {
            Validator.Ensure(value >= 0, nameof(CasesWon), "Кількість справ не може бути від'ємною.");
            _casesWon = value;
        }
    }

    public override string Id => LicenseNumber;

    public int RecitedPoemsCount
    {
        get => _poems.RecitedCount;
        set => _poems.RecitedCount = value;
    }

    public string LastRecitedPoem => _poems.LastPoem;

    public void WinCase() => CasesWon++;

    public void RecitePoem(string title) => _poems.Recite(title);
}
