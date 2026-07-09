namespace TASK_4;

internal static class CustomStringArrSort
{
    public static IEnumerable<string> SortByLength(this string[] arr)
    {
        return from s in arr orderby s.Length select s;
    }

    public static IEnumerable<string> SortByLengthRevers(this string[] arr)
    {
        return from s in arr orderby s.Length descending select s;
    }
}