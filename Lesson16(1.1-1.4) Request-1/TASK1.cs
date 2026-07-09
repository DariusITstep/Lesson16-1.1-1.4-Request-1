namespace TASK_1;

internal static class RequestIntArr
{
    public static void InitArr(this int[] arr, Random rnd)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rnd.Next(100);
        }
    }

    public static IEnumerable<int> GetAllArr(this int[] arr)
    {
        return from i in arr select i;
    }

    public static IEnumerable<int> GetEven(this int[] arr)
    {
        return from i in arr where (i % 2 == 0) select i;
    }

    public static IEnumerable<int> GetOdd(this int[] arr)
    {
        return from i in arr where (i % 2 != 0) select i;
    }

    public static IEnumerable<int> GetGreaterThan(this int[] arr, int target)
    {
        return from i in arr where (i > target) select i;
    }

    public static IEnumerable<int> GetRange(this int[] arr, int min, int max)
    {
        return from i in arr where (i > min && i < max) select i;
    }

    public static IEnumerable<int> GetMultiple7AndSort(this int[] arr)
    {
        return from i in arr where (i % 7 == 0) orderby i select i;
    }

    public static IEnumerable<int> GetMultiple8AndSortDec(this int[] arr)
    {
        return from i in arr where (i % 8 == 0) orderby i descending select i;
    }

}