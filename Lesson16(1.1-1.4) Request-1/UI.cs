using static TASK_1.RequestIntArr;
using static TASK_2.RequestStringArr;
using TASK_3;
using static TASK_4.CustomStringArrSort;
using static System.Console;



internal class UI
{
    Random rnd = new Random();
    private Dictionary<char, Action> menu;

    public UI()
    {
        menu = new Dictionary<char, Action>
        {
            { '1', Task1 },
            { '2', Task2 },
            { '3', Task3 },
            { '4', Task4 }
        };
    }

    public void StartUI()
    {
        while (true)
        {
            Clear();
            WriteLine("SELECT TASK 1-4 OR 0 TO EXIT:");
            WriteLine("1 - Request int array");
            WriteLine("2 - Request string array");
            WriteLine("3 - Request students object");
            WriteLine("4 - Cusstom sort string array");
            Write(">>> ");

            if (!char.TryParse(ReadLine(), out char choice))
            {
                WriteLine("Invalid input!");
                WriteLine("\nPress any key...");
                ReadKey();
                continue;
            }

            if (choice == '0') { break; }

            if (menu.ContainsKey(choice))
            {
                Clear();
                try
                {
                    menu[choice].Invoke();
                }
                catch (Exception ex)
                {
                    WriteLine($"Error: {ex.Message}");
                }
                WriteLine("\nPress any key...");
                ReadKey();
            }
            else
            {
                WriteLine("Invalid choice!");
                ReadKey();
            }
        }
    }

    private void Task1()
    {
        WriteLine("TASK 1: Request int array");

        int[] arr = new int[15];
        arr.InitArr(rnd);

        WriteLine($"Current array: {string.Join(" ", arr)}");
        WriteLine($"All array: {string.Join(" ", arr.GetAllArr())}");
        WriteLine($"Only even: {string.Join(" ", arr.GetEven())}");
        WriteLine($"Only odd: {string.Join(" ", arr.GetOdd())}");
        WriteLine($"Only greater than 50: {string.Join(" ", arr.GetGreaterThan(50))}");
        WriteLine($"Only range from 25 to 75: {string.Join(" ", arr.GetRange(25, 75))}");
        WriteLine($"Only mul 7 and sort: {string.Join(" ", arr.GetMultiple7AndSort())}");
        WriteLine($"Only mul 8 and sortDec: {string.Join(" ", arr.GetMultiple8AndSortDec())}");
    }

    private void Task2()
    {
        WriteLine("Request string array");

        string[] arr = { "Nevada", "New York", "Amsterdam", "Siam", "Neapolis", "Dnipro", "Lviv", "Odessa" };

        WriteLine($"Current array: {string.Join(", ", arr.PrintAllArr())}");
        WriteLine($"Only length 6: {string.Join(", ", arr.PrintLengthBy(6))}");
        WriteLine($"Only start with A: {string.Join(", ", arr.PrintStartWithA())}");
        WriteLine($"Only end with M: {string.Join(", ", arr.PrintEndWithM())}");
        WriteLine($"Only start with N and end with K: {string.Join(", ", arr.PrintStartNEndK())}");
        WriteLine($"Only start with Ne: {string.Join(", ", arr.PrintStartNeAndSortDec())}");
    }

    private void Task3()
    {
        WriteLine($"TASK 3: Request students object");

        Manager manager = new Manager();
        manager.AddStudent(new Student("Boris", "Jonson", 20, "Oxford"));
        manager.AddStudent(new Student("Boris", "Jackson", 19, "Oxford"));
        manager.AddStudent(new Student("Brok", "Wizer", 19, "Cambridge"));
        manager.AddStudent(new Student("Willson", "Brohlovskiy", 21, "MIT"));
        manager.AddStudent(new Student("Daniel", "Silver", 26, "MIT"));        

        WriteLine($"Current students:\n{string.Join("\n", manager.AllStudents())}");
        WriteLine($"Only Borises:\n{string.Join("\n", manager.OnlyBoris())}");
        WriteLine($"Only surname start with Bro:\n{string.Join("\n", manager.OnlyBro())}");
        WriteLine($"Only age big 19\n{string.Join("\n", manager.OnlyAgeBig19())}");
        WriteLine($"Only age big 20 and low 23:\n{string.Join("\n", manager.OnlyAgeBig20AndLow23())}");
        WriteLine($"Only education MIT:\n{string.Join("\n", manager.OnlyEducationMIT())}");
        WriteLine($"Only education Oxford and age big 18:\n{string.Join("\n", manager.OnlyEducationOxfordAndReverse())}");
    }

    private void Task4()
    {
        WriteLine("TASK 4: Custom sort string array");

        string[] arr = { "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "MAXLENGTH" };

        WriteLine($"Current array: {string.Join(", ", arr)}");
        WriteLine($"Sort by length low->big: {string.Join(", ", arr.SortByLength())}");
        WriteLine($"Sort by length big->low: {string.Join(", ", arr.SortByLengthRevers())}");
    }
}