class FullName
{
    public string FirstName { get; set; }
    public string Surname { get; set; }
    public string Lastname { get; set; }
}

class Address
{
    public string Country { get; set; }
    public string Region { get; set; }
    public string City { get; set; }
    public string Street { get; set; }
    public string HouseNumber { get; set; }
    public string Korpus { get; set; }
    public string PostalCode { get; set; }
}

class Birth
{
    public int BirthDay { get; set; }
    public int BirthMonth { get; set; }
    public int BirthYear { get; set; }
    public string ZnakZodiaka { get; set; }
}

class Enrollment
{
    public int StartDay { get; set; }
    public int StartMonth { get; set; }
    public int StartYear { get; set; }
    public int Kurs { get; set; }
    public string GroupName { get; set; }
    public string Specialization { get; set; }
    public int StudentsCount { get; set; }
}

class Attendance
{
    public int LessonsVisited { get; set; }
    public int LessonsLate { get; set; }
}

class Course
{
    public string TeacherName { get; set; }
    public string SubjectName { get; set; }
}

class Grades
{
    public List<int> DzRates { get; set; } = new();
    public List<int> PracticeRates { get; set; } = new();
    public List<int> ExamRates { get; set; } = new();
    public List<int> ZachetRates { get; set; } = new();

    public double DzAverageRate => Avg(DzRates);
    public double PracticeAverageRate => Avg(PracticeRates);
    public double ExamAverageRate => Avg(ExamRates);
    public int ZachetCount => ZachetRates.Count;
    public double ZachetAverageRate => Avg(ZachetRates);
    public double TotalAverageRate => Avg(DzRates.Concat(PracticeRates).Concat(ExamRates).Concat(ZachetRates).ToList());

    static double Avg(List<int> l) => l.Count == 0 ? 0 : l.Average();
}

class Student
{
    public FullName Name { get; set; } = new();
    public Address Address { get; set; } = new();
    public Birth Birth { get; set; } = new();
    public Enrollment Enrollment { get; set; } = new();
    public Attendance Attendance { get; set; } = new();
    public Course Course { get; set; } = new();
    public Grades Grades { get; set; } = new();
}

class Program
{
    static void Main()
    {
    }
}
