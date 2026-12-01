using System.Collections.Generic;
using System;
using System.Linq;

public class Student
{
    private string _lastName = "";

    public string LastName
    {
    get { return _lastName; }
    private set { _lastName = value; }
    }

    private string _firstName = "";

    public string FirstName
    {
    get { return _firstName; }
    private set { _firstName = value; }
    }

    private string _middleName = "";

    public string MiddleName
    {
    get { return _middleName; }
    private set { _middleName = value; }
    }

    private DateTime? _dateOfBirth;

    public DateTime? DateOfBirth
    {
        get { return _dateOfBirth; }
        private set { _dateOfBirth = value; }
    }

    private string _homeAddress = "";

    public string HomeAddress
    {
    get { return _homeAddress; }
    private set { _homeAddress = value; }
    }

    private string _mobilePhoneNumber = "";

    public string MobilePhoneNumber
    {
    get { return _mobilePhoneNumber; }
    private set { _mobilePhoneNumber = value; }
    }
    private List<int> _creditGrades = new List<int>();

    private void ValidateGrade(int grade)
    {
        if (grade < 1 || grade > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(grade),
                "Оцінка повинна бути між 1 та 100.");
        }
    }

    public IReadOnlyList<int> CreditGrades
    {
        get { return _creditGrades.AsReadOnly(); }
    }
    public void AddCreditGrade(int grade)
    {
        ValidateGrade(grade);
        _creditGrades.Add(grade);
    }
    
    private List<int> _courseworkGrades = new List<int>();

    public IReadOnlyList<int> CourseworkGrades
    {
        get { return _courseworkGrades.AsReadOnly(); }
    }
    public void AddCourseworkGrade(int grade)
    {
        ValidateGrade(grade);
        _courseworkGrades.Add(grade);
    }

    private List<int> _examGrades = new List<int>();

    public IReadOnlyList<int> ExamGrades
    {
        get { return _examGrades.AsReadOnly(); }
    }
    public void AddExamGrade(int grade)
    {
        ValidateGrade(grade);
        _examGrades.Add(grade);
    }

    public void DisplayStudentInfo()
    {
        Console.WriteLine($"Студент: {LastName} {FirstName} {MiddleName}");

        if (DateOfBirth.HasValue)
        {
        Console.WriteLine($"Дата народження: {DateOfBirth.Value:dd.MM.yyyy}");
        }
        else
        {
        Console.WriteLine("Дата народження: Не вказано");
        }

        Console.WriteLine($"Адреса проживання: {HomeAddress}");
        Console.WriteLine($"Номер мобільного телефону: {MobilePhoneNumber}");

        Console.WriteLine($"Оцінки за заліки: {string.Join(", ", CreditGrades)}");
        Console.WriteLine($"Оцінки за курсові роботи: {string.Join(", ", CourseworkGrades)}");
        Console.WriteLine($"Оцінки за іспити: {string.Join(", ", ExamGrades)}");

        Console.WriteLine($"Середній бал: {AverageGrade?.ToString("F2") ?? "Немає оцінок"}");
    }

    public Student()
    {
    }

    public Student (string lastName, string firstName, string middleName)
    {
        LastName = lastName;
        FirstName = firstName;
        MiddleName = middleName;
    }

    public Student (string lastName, string firstName, string middleName, DateTime dateOfBirth)
    : this (lastName, firstName, middleName)
    {
        DateOfBirth = dateOfBirth;
    }

    public Student (string lastName, string firstName, string middleName, DateTime dateOfBirth, string homeAddress, string mobilePhoneNumber)
    : this (lastName, firstName, middleName, dateOfBirth)
    {
        HomeAddress = homeAddress;
        MobilePhoneNumber = mobilePhoneNumber;
    }

  // Конструктор копіювання
    public Student(Student originalStudent)
    {
        if (originalStudent == null)
        {
            throw new ArgumentNullException(nameof(originalStudent));
        }

        LastName = originalStudent.LastName;
        FirstName = originalStudent.FirstName;
        MiddleName = originalStudent.MiddleName;
        DateOfBirth = originalStudent.DateOfBirth;
        HomeAddress = originalStudent.HomeAddress;
        MobilePhoneNumber = originalStudent.MobilePhoneNumber;

        _creditGrades = new List<int>(originalStudent._creditGrades);
        _courseworkGrades = new List<int>(originalStudent._courseworkGrades);
        _examGrades = new List<int>(originalStudent._examGrades);
    }


// Зробимо обчислення середнього бала за всіма наявними оцінками: заліками, курсовими роботами та іспитами.
// Якщо оцінок немає, повертаємо null.

    public double? AverageGrade
{
    get
    {
        var allGrades = _creditGrades
            .Concat(_courseworkGrades)
            .Concat(_examGrades);

        int count = allGrades.Count();

    if (!allGrades.Any())
    {
        return null;
    }

    return allGrades.Average();

    }
}

}


