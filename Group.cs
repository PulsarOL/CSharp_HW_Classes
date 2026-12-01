using System;
using System.Collections.Generic;
using System.Linq;

public class Group
{
    // Конструктор без параметрів
    public Group()
    {
        
    }

public Group(string groupName, string specialtyGroup, int academicCourse)
{
    GroupName = groupName;
    SpecialtyGroup = specialtyGroup;
    AcademicCourse = academicCourse;
}

    // Конструктор зі списком студентів
    public Group(List<Student> students)
    {
        if (students == null)
        {
            throw new ArgumentNullException(nameof(students));
        }

        _students = new List<Student>(students);
    }

        
    // Конструктор копіювання
    public Group(Group originalGroup)
    {
        if (originalGroup == null)
        {
            throw new ArgumentNullException(nameof(originalGroup));
        }

        GroupName = originalGroup.GroupName;
        SpecialtyGroup = originalGroup.SpecialtyGroup;
        AcademicCourse = originalGroup.AcademicCourse;

        _students = originalGroup._students
            .Select(student => new Student(student))
            .ToList();
    }
    
    
    private List<Student> _students = new List<Student>();

    public IReadOnlyList<Student> Students
    {
    get { return _students.AsReadOnly(); }
    }

    public void AddStudent(Student student)
    {
    if (student == null)
    {
        throw new ArgumentNullException(nameof(student));
    }

    if (_students.Contains(student))
    {
    throw new InvalidOperationException("Студент вже є в цій групі.");
    }

    _students.Add(student);
    }

    private string _groupName = "";

    public string GroupName
    {
        get { return _groupName; }
        private set { _groupName = value;}
    }

    private string _specialtyGroup = "";

    public string SpecialtyGroup
    {
        get { return _specialtyGroup; }
        private set { _specialtyGroup = value; }
    }

    private int _academicCourse = 1;

    public int AcademicCourse
    {
        get { return _academicCourse; }
        private set 
        {  
           if (value < 1|| value > 5)
           {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Номер курсу повинен бути від 1 до 5."
                );
           } 
           _academicCourse = value;
        }
    }

public void DisplayStudents()
{
    Console.WriteLine($"Група: {GroupName}");
    Console.WriteLine($"Спеціалізація: {SpecialtyGroup}");

    List<Student> sortedStudents = new List<Student>(_students);

    sortedStudents.Sort((studentA, studentB) =>
    {
    int result = string.Compare(studentA.LastName, studentB.LastName);

    if (result == 0)
    {
        return string.Compare(studentA.FirstName, studentB.FirstName);
    }

    return result;
    });
    
    for (int i = 0; i < sortedStudents.Count; i++)
    {
    Console.WriteLine($"{i + 1}. {sortedStudents[i].LastName} {sortedStudents[i].FirstName}");
    }
   
}

public void TransferStudent(Student student, Group targetGroup)
{
    if (student == null)
    {
        throw new ArgumentNullException(nameof(student));
    }

    if (targetGroup == null)
    {
        throw new ArgumentNullException(nameof(targetGroup));
    }

    if (!_students.Contains(student))
    {
        throw new InvalidOperationException("Студента немає в цій групі.");
    }

    if (targetGroup == this)
{
    return;
}

    targetGroup.AddStudent(student);
    _students.Remove(student);
    
}

// Відрахування студентів, середній бал яких нижче 65.
// Студентів без оцінок не відраховуємо.

public void ExpelStudentsWhoFailedSession()
{
    _students.RemoveAll(student =>
        student.AverageGrade.HasValue &&
        student.AverageGrade.Value < 65);
}

// Відрахування одного студента з найнижчим середнім балом.

public void ExpelWorstStudents()
{
    var studentsWithGrades = _students
        .Where(student => student.AverageGrade.HasValue)
        .ToList();

    if (studentsWithGrades.Count == 0)
    {
        return;
    }

    Student worstStudent = studentsWithGrades
        .OrderBy(student => student.AverageGrade)
        .First();

    _students.Remove(worstStudent);
}

}