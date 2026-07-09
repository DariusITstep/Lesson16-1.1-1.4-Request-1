namespace TASK_2;

internal static class RequestStringArr
{
    public static IEnumerable<string> PrintAllArr(this string[] arr)
    {
        return from s in arr select s;
    }

    public static IEnumerable<string> PrintLengthBy(this string[] arr, int length)
    {
        return from s in arr where s.Length == length select s;
    }

    public static IEnumerable<string> PrintStartWithA(this string[] arr)
    {
        return from s in arr where s.ToUpper().StartsWith("A") select s;
    }

    public static IEnumerable<string> PrintEndWithM(this string[] arr)
    {
        return from s in arr where s.ToUpper().EndsWith("M") select s;
    }

    public static IEnumerable<string> PrintStartNEndK(this string[] arr)
    {
        return from s in arr where s.ToUpper().StartsWith("N") && s.ToUpper().EndsWith("K") select s;
    }

    public static IEnumerable<string> PrintStartNeAndSortDec(this string[] arr)
    {
        return from s in arr where s.ToUpper().StartsWith("NE") orderby s descending select s;
    }
}