namespace TASK_3;

internal class Student
{
    private string _name;
    private string _surName;
    private uint _age;
    private string _education;

    public string Name
    {
        get => _name;
        private set => _name = (string.IsNullOrWhiteSpace(value)) ? throw new ArgumentException("Wrong name!") : value;
    }

    public string SurName
    {
        get => _surName;
        private set => _surName = (string.IsNullOrWhiteSpace(value)) ? throw new ArgumentException("Wrong surname!") : value; 
    }

    public uint Age
    {
        get => _age;
        private set => _age = (value > 100) ? throw new ArgumentException("Wrong age!") : value;
    }

    public string Education
    {
        get => _education;
        private set => _education = (string.IsNullOrWhiteSpace(value)) ? throw new ArgumentException("Wrong education!") : value;
    }

    public Student(string name, string surname, uint age, string education)
    {
        Name = name;
        SurName = surname;
        Age = age;
        Education = education;
    }

    public override string ToString()
    {
        return $"Name: {Name}, SurName: {SurName}, Age: {Age}, Education: {Education}";
    }
}

internal class Manager
{
    private List<Student> _students = new List<Student>();

    public List<Student> Students { get => _students; }

    public void AddStudent(Student student) { _students.Add(student); }

    public IEnumerable<Student> AllStudents()
    {
        return from s in _students select s;
    }

    public IEnumerable<Student> OnlyBoris()
    {
        return from s in _students.Where(x => x.Name == "Boris") select s;
    }

    public IEnumerable<Student> OnlyBro()
    {
        return from s in _students where s.SurName.ToUpper().StartsWith("BRO") select s;
    }

    public IEnumerable<Student> OnlyAgeBig19()
    {
        return from s in _students.Where(x => x.Age > 19) select s;
    }

    public IEnumerable<Student> OnlyAgeBig20AndLow23()
    {
        return from s in _students.Where(x =>x.Age > 20 && x.Age < 23) select s;
    }

    public IEnumerable<Student> OnlyEducationMIT()
    {
        return from s in _students.Where(x => x.Education.Equals("MIT")) select s;
    }

    public IEnumerable<Student> OnlyEducationOxfordAndReverse()
    {
        return from s in _students where s.Education == "Oxford" && s.Age > 18 orderby s.Age descending select s;
    }

}