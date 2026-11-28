namespace Lab3_1.Storage;

/// <summary>
/// Абстракція сховища записів (IoC: верхні рівні залежать від інтерфейсу, а не від файлу).
/// </summary>
public interface IRecordStorage
{
    /// <summary>Читає всі записи з джерела даних.</summary>
    Record[] ReadAll();

    /// <summary>Перезаписує джерело даних переданими записами.</summary>
    void WriteAll(Record[] records);

    /// <summary>Дописує один запис у кінець джерела даних.</summary>
    void Append(Record record);
}
