using Lab3_1.App.Domain;

namespace Lab3_1.App.Services;

/// <summary>
/// Обробка БД за варіантом 4: студенти 5-го курсу, які служили в армії.
/// </summary>
public sealed class StudentAnalytics
{
    public const int TargetCourse = 5;

    public Student[] GetArmyVeteransOfFifthCourse(Person[] people)
    {
        Student[] result = Array.Empty<Student>();
        foreach (Person person in people)
        {
            if (person is Student { Course: TargetCourse, ServedInArmy: true } student)
                result = ArrayUtils.Append(result, student);
        }

        return result;
    }
}
