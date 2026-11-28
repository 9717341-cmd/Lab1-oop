using System.Text;
using System.Text.RegularExpressions;

namespace Lab3_1.Storage;

/// <summary>
/// Робота з одним текстовим файлом-джерелом даних через потоки
/// (FileStream + StreamReader/StreamWriter). Записи різних типів зберігаються в одному файлі.
/// Тут немає ні виводу на консоль, ні маніпуляцій з бізнес-даними.
/// </summary>
public sealed class TextFileRecordStorage : IRecordStorage
{
    private const string RecordEnd = "};";

    private static readonly Regex FieldRegex =
        new("\"(?<name>[^\"]*)\"\\s*:\\s*\"(?<value>[^\"]*)\"", RegexOptions.Compiled);

    private readonly string _filePath;

    public TextFileRecordStorage(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));

        _filePath = filePath;
    }

    public string FilePath => _filePath;

    public Record[] ReadAll()
    {
        if (!File.Exists(_filePath))
            return Array.Empty<Record>();

        Record[] records = Array.Empty<Record>();

        using var stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read);
        using var reader = new StreamReader(stream, Encoding.UTF8);

        string header = null;
        var body = new StringBuilder();
        string line;

        // Поелементне (порядкове) читання файлу
        while ((line = reader.ReadLine()) != null)
        {
            string trimmed = line.Trim();
            if (trimmed.Length == 0)
                continue;

            if (header == null)
            {
                header = trimmed;
                continue;
            }

            body.AppendLine(trimmed);

            if (trimmed.EndsWith(RecordEnd, StringComparison.Ordinal))
            {
                records = Append(records, ParseRecord(header, body.ToString()));
                header = null;
                body.Clear();
            }
        }

        if (header != null)
            throw new FormatException($"Запис \"{header}\" у файлі не завершено символами \"{RecordEnd}\".");

        return records;
    }

    public void WriteAll(Record[] records)
    {
        using StreamWriter writer = CreateWriter(append: false);
        foreach (Record record in records ?? Array.Empty<Record>())
            WriteRecord(writer, record);
    }

    public void Append(Record record)
    {
        if (record == null)
            throw new ArgumentNullException(nameof(record));

        using StreamWriter writer = CreateWriter(append: true);
        WriteRecord(writer, record);
    }

    private StreamWriter CreateWriter(bool append)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(_filePath));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var stream = new FileStream(_filePath, append ? FileMode.Append : FileMode.Create, FileAccess.Write);
        return new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    /// <summary>Поелементний запис: тип, назва, далі кожен атрибут окремо.</summary>
    private static void WriteRecord(StreamWriter writer, Record record)
    {
        writer.Write(record.TypeName);
        writer.Write(' ');
        writer.WriteLine(record.ObjectName);

        writer.Write("{ ");
        for (int i = 0; i < record.Fields.Length; i++)
        {
            if (i > 0)
                writer.WriteLine(",");

            writer.Write('"');
            writer.Write(record.Fields[i].Name);
            writer.Write("\": \"");
            writer.Write(record.Fields[i].Value);
            writer.Write('"');
        }

        writer.WriteLine(RecordEnd);
    }

    private static Record ParseRecord(string header, string body)
    {
        string[] headerParts = header.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (headerParts.Length != 2)
            throw new FormatException($"Некоректний заголовок запису: \"{header}\". Очікується \"Тип Назва\".");

        MatchCollection matches = FieldRegex.Matches(body);
        var fields = new Field[matches.Count];
        for (int i = 0; i < matches.Count; i++)
            fields[i] = new Field(matches[i].Groups["name"].Value, matches[i].Groups["value"].Value);

        return new Record(headerParts[0], headerParts[1], fields);
    }

    private static Record[] Append(Record[] source, Record item)
    {
        var result = new Record[source.Length + 1];
        Array.Copy(source, result, source.Length);
        result[^1] = item;
        return result;
    }
}
