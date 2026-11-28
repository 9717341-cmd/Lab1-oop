namespace Lab3_1.App.Services;

/// <summary>
/// Допоміжні операції над масивами (колекції в цій роботі заборонені).
/// </summary>
public static class ArrayUtils
{
    public static T[] Append<T>(T[] source, T item)
    {
        var result = new T[source.Length + 1];
        Array.Copy(source, result, source.Length);
        result[^1] = item;
        return result;
    }

    public static T[] Concat<T>(T[] first, T[] second)
    {
        var result = new T[first.Length + second.Length];
        Array.Copy(first, result, first.Length);
        Array.Copy(second, 0, result, first.Length, second.Length);
        return result;
    }

    public static T[] Where<T>(T[] source, Predicate<T> predicate)
    {
        T[] result = Array.Empty<T>();
        foreach (T item in source)
        {
            if (predicate(item))
                result = Append(result, item);
        }

        return result;
    }
}
