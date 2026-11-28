using System.Globalization;
using Lab3_1.App.Domain;
using Lab3_1.Storage;

namespace Lab3_1.App.Mapping;

public sealed class StudentMapper : PersonMapper<Student>
{
    public override string TypeName => "Student";

    protected override Field[] GetSpecificFields(Student student) => new Field[]
    {
        new("course", ToText(student.Course)),
        new("studentId", student.StudentId),
        new("servedInArmy", student.ServedInArmy ? "yes" : "no"),
        new("militaryId", student.MilitaryId),
        new("recitedPoems", ToText(student.RecitedPoemsCount))
    };

    protected override Student Create(Record record)
    {
        var student = new Student(
            Required(record, "firstname"),
            Required(record, "lastname"),
            int.Parse(Required(record, "course"), CultureInfo.InvariantCulture),
            Required(record, "studentId"));

        bool served = record.GetValue("servedInArmy") == "yes";
        student.SetMilitaryService(served, served ? Required(record, "militaryId") : null);
        student.RecitedPoemsCount = ReadInt(record, "recitedPoems", 0);
        return student;
    }
}

public sealed class FootballPlayerMapper : PersonMapper<FootballPlayer>
{
    public override string TypeName => "FootballPlayer";

    protected override Field[] GetSpecificFields(FootballPlayer player) => new Field[]
    {
        new("license", player.License),
        new("team", player.Team),
        new("matches", ToText(player.MatchesPlayed)),
        new("goals", ToText(player.Goals))
    };

    protected override FootballPlayer Create(Record record) =>
        new(Required(record, "firstname"), Required(record, "lastname"), Required(record, "license"))
        {
            Team = record.GetValue("team"),
            MatchesPlayed = ReadInt(record, "matches", 0),
            Goals = ReadInt(record, "goals", 0)
        };
}

public sealed class LawyerMapper : PersonMapper<Lawyer>
{
    public override string TypeName => "Lawyer";

    protected override Field[] GetSpecificFields(Lawyer lawyer) => new Field[]
    {
        new("licenseNumber", lawyer.LicenseNumber),
        new("specialization", lawyer.Specialization),
        new("casesWon", ToText(lawyer.CasesWon)),
        new("recitedPoems", ToText(lawyer.RecitedPoemsCount))
    };

    protected override Lawyer Create(Record record) =>
        new(Required(record, "firstname"), Required(record, "lastname"), Required(record, "licenseNumber"))
        {
            Specialization = record.GetValue("specialization"),
            CasesWon = ReadInt(record, "casesWon", 0),
            RecitedPoemsCount = ReadInt(record, "recitedPoems", 0)
        };
}
