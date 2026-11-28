namespace Lab3_1.App.Domain;

/// <summary>
/// Уміння «Декламувати вірші». Інтерфейс, бо це поведінка, яку можуть мати
/// не пов'язані між собою типи (студент, юрист, ...).
/// </summary>
public interface IPoemReciter
{
    int RecitedPoemsCount { get; set; }
    string LastRecitedPoem { get; }
    void RecitePoem(string title);
}

/// <summary>
/// Реалізація уміння, яку класи підключають композицією (composition over inheritance):
/// Student і Lawyer не дублюють логіку, а делегують її цьому об'єкту.
/// </summary>
public sealed class PoemRecitationSkill
{
    private int _recitedCount;

    public int RecitedCount
    {
        get => _recitedCount;
        set
        {
            if (value < 0)
                throw new ArgumentException("Кількість віршів не може бути від'ємною.", nameof(value));
            _recitedCount = value;
        }
    }

    public string LastPoem { get; private set; }

    public void Recite(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Назва вірша не може бути порожньою.", nameof(title));

        LastPoem = title.Trim();
        _recitedCount++;
    }
}
