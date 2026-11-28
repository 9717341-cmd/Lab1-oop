using Lab3_1.App.Validation;

namespace Lab3_1.App.Domain;

/// <summary>
/// Футболіст: ліцензія гравця (обов'язкова, унікальна), команда (необов'язкова),
/// кількість матчів та голів.
/// </summary>
public class FootballPlayer : Person
{
    public const string DefaultTeam = "Вільний агент";

    private string _license;
    private string _team = DefaultTeam;
    private int _matchesPlayed;
    private int _goals;

    public FootballPlayer(string firstName, string lastName, string license)
        : base(firstName, lastName)
    {
        License = license;
    }

    public string License
    {
        get => _license;
        private set
        {
            Validator.Ensure(Validator.IsValidPlayerLicense(value), nameof(License),
                $"Некоректна ліцензія гравця: \"{value}\" (формат FP-123456).");
            _license = value;
        }
    }

    /// <summary>Необов'язковий атрибут: якщо не задано — «Вільний агент».</summary>
    public string Team
    {
        get => _team;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _team = DefaultTeam;
                return;
            }

            Validator.Ensure(Validator.IsValidText(value), nameof(Team), $"Некоректна назва команди: \"{value}\".");
            _team = value;
        }
    }

    public int MatchesPlayed
    {
        get => _matchesPlayed;
        set
        {
            Validator.Ensure(value >= 0, nameof(MatchesPlayed), "Кількість матчів не може бути від'ємною.");
            _matchesPlayed = value;
        }
    }

    public int Goals
    {
        get => _goals;
        set
        {
            Validator.Ensure(value >= 0, nameof(Goals), "Кількість голів не може бути від'ємною.");
            _goals = value;
        }
    }

    public override string Id => License;

    /// <summary>Зіграти матч і забити певну кількість голів.</summary>
    public void PlayMatch(int goalsScored)
    {
        Validator.Ensure(goalsScored >= 0, nameof(goalsScored), "Кількість голів не може бути від'ємною.");
        MatchesPlayed++;
        Goals += goalsScored;
    }
}
