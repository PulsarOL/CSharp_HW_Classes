Console.OutputEncoding = System.Text.Encoding.UTF8;
Student student1 = new Student("Козак", "Ніна", "Іванівна");

Student student2 = new Student(
    "Мельниченко",
    "Олексій",
    "Анатолійович",
    new DateTime(2005, 4, 15) 
);
student2.DisplayStudentInfo();

Student student3 = new Student(
    "Гусев",
    "Ігор",
    "Станіславович",
    new DateTime(2005, 9, 19),
    "м. Одеса, вул. Мечнікова, буд. 30, кв. 25",
    "+380964923516"
);
student3.DisplayStudentInfo();

student1.AddCreditGrade(75);
student1.AddCreditGrade(82);

student1.AddCourseworkGrade(90);
student1.AddCourseworkGrade(78);

student1.AddExamGrade(85);
student1.AddExamGrade(91);

student1.DisplayStudentInfo();

Group group1 = new Group("БМК-0113", "Біомедична кібернетика", 2);

group1.AddStudent(student1);
group1.AddStudent(student2);
group1.AddStudent(student3);
group1.DisplayStudents();

Console.WriteLine($"Кількість студентів у групі: {group1.Students.Count}");

Console.WriteLine(group1.GroupName);
Console.WriteLine(group1.SpecialtyGroup);
Console.WriteLine(group1.AcademicCourse);

Group group2 = new Group("БМК-0114", "Біомедична кібернетика", 2);
group1.TransferStudent(student1, group2);
Console.WriteLine("\nПочаткова група:");
group1.DisplayStudents();

Console.WriteLine("\nНова група:");
group2.DisplayStudents();

Console.WriteLine(
    $"Середній бал студента 1: {student1.AverageGrade?.ToString("F2") ?? "Немає оцінок"}");
Console.WriteLine(
    $"Середній бал студента 2: {student2.AverageGrade?.ToString("F2") ?? "Немає оцінок"}");

student2.AddCreditGrade(50);
student2.AddCourseworkGrade(60);
student2.AddExamGrade(55);
Console.WriteLine("\nВідрахування студентів, які не склали сесію:");

group1.ExpelStudentsWhoFailedSession();

group1.DisplayStudents();

Student student4 = new Student("Петренко", "Анна", "Іванівна");
Student student5 = new Student("Сидоренко", "Олег", "Петрович");
Student student6 = new Student("Бондар", "Ірина", "Олександрівна");

student4.AddExamGrade(70);
student5.AddExamGrade(50);
student6.AddExamGrade(50);

Group group3 = new Group("БМК-0115", "Біомедична кібернетика", 2);

group3.AddStudent(student4);
group3.AddStudent(student5);
group3.AddStudent(student6);

Console.WriteLine("\nГрупа до відрахування найгірших студентів:");
group3.DisplayStudents();

group3.ExpelWorstStudents();

Console.WriteLine("\nГрупа після відрахування найгірших студентів:");
group3.DisplayStudents();

// Перевірка повторного додавання студента
try
{
    group2.AddStudent(student1);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Помилка: {ex.Message}");
}

Group groupCopy = new Group(group2);

Console.WriteLine("\nКопія групи:");
groupCopy.DisplayStudents();

Console.WriteLine($"Кількість студентів у копії: {groupCopy.Students.Count}");

groupCopy.AddStudent(student4);

groupCopy.Students[0].AddExamGrade(95);

Console.WriteLine(
    $"Середній бал у копії: {groupCopy.Students[0].AverageGrade}");

Console.WriteLine(
    $"Середній бал в оригіналі: {group2.Students[0].AverageGrade}");

Console.WriteLine("\nОригінальна група після зміни копії:");
group2.DisplayStudents();

Console.WriteLine("\nКопія після додавання студента:");
groupCopy.DisplayStudents();

// Перевірка відрахування з порожньої групи
Group emptyGroup = new Group("Тестова група", "Тест", 1);

Console.WriteLine("\nПеревірка порожньої групи:");

emptyGroup.ExpelStudentsWhoFailedSession();
emptyGroup.ExpelWorstStudents();

emptyGroup.DisplayStudents();

Console.WriteLine($"Кількість студентів: {emptyGroup.Students.Count}");

// Перевірка групи зі студентами без оцінок
Group noGradesGroup = new Group("Група без оцінок", "Тест", 1);

Student studentA = new Student("Іваненко", "Іван", "Іванович");
Student studentB = new Student("Петренко", "Петро", "Петрович");

noGradesGroup.AddStudent(studentA);
noGradesGroup.AddStudent(studentB);

noGradesGroup.ExpelStudentsWhoFailedSession();
noGradesGroup.ExpelWorstStudents();

Console.WriteLine("\nПеревірка групи без оцінок:");
noGradesGroup.DisplayStudents();

Console.WriteLine($"Кількість студентів: {noGradesGroup.Students.Count}");

// Перевірка групи з одним студентом
Group oneStudentGroup = new Group("Група з одним студентом", "Тест", 1);

Student singleStudent = new Student("Коваленко", "Марія", "Іванівна");
singleStudent.AddExamGrade(45);

oneStudentGroup.AddStudent(singleStudent);

Console.WriteLine("\nГрупа до відрахування:");
oneStudentGroup.DisplayStudents();

oneStudentGroup.ExpelStudentsWhoFailedSession();

Console.WriteLine("\nПісля відрахування тих, хто не склав сесію:");
oneStudentGroup.DisplayStudents();

// Перевірка граничних значень оцінок
Student testStudent = new Student("Тест", "Студент", "Тестович");

testStudent.AddExamGrade(1);
testStudent.AddExamGrade(100);

Console.WriteLine("\nПеревірка допустимих оцінок:");
Console.WriteLine(string.Join(", ", testStudent.ExamGrades));

try
{
    testStudent.AddExamGrade(0);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Помилка оцінки 0: {ex.Message}");
}

try
{
    testStudent.AddExamGrade(101);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Помилка оцінки 101: {ex.Message}");
}

// Перевірка допустимих номерів курсу
Console.WriteLine("\nПеревірка номерів курсу:");

Group testGroup1 = new Group("Тест", "Тест", 1);
Group testGroup5 = new Group("Тест", "Тест", 5);

Console.WriteLine($"Курс: {testGroup1.AcademicCourse}");
Console.WriteLine($"Курс: {testGroup5.AcademicCourse}");

try
{
    Group invalidGroup = new Group("Тест", "Тест", 0);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Помилка курсу 0: {ex.Message}");
}

try
{
    Group invalidGroup = new Group("Тест", "Тест", 6);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Помилка курсу 6: {ex.Message}");
}

// Перевірка переведення відсутнього студента
Group sourceGroup = new Group("Група А", "Тест", 1);
Group targetGroup = new Group("Група Б", "Тест", 1);

Student absentStudent = new Student("Тест", "Студент", "Тестович");

try
{
    sourceGroup.TransferStudent(absentStudent, targetGroup);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Помилка переведення: {ex.Message}");
}

Console.WriteLine($"У вихідній групі: {sourceGroup.Students.Count}");
Console.WriteLine($"У цільовій групі: {targetGroup.Students.Count}");

// Перевірка переведення студента до тієї самої групи
Group sameGroup = new Group("Група В", "Тест", 1);

Student sameStudent = new Student(
    "Коваленко", "Марія", "Іванівна");

sameGroup.AddStudent(sameStudent);

sameGroup.TransferStudent(sameStudent, sameGroup);

Console.WriteLine("\nПереведення до тієї самої групи:");
sameGroup.DisplayStudents();

Console.WriteLine($"Кількість студентів: {sameGroup.Students.Count}");

Group sourceWithStudent = new Group("K2", "Тест", 1);
Group targetWithStudent = new Group("K3", "Тест", 1);

Student duplicateStudent = new Student(
    "Тест", "Студент", "Тестович");

sourceWithStudent.AddStudent(duplicateStudent);
targetWithStudent.AddStudent(duplicateStudent);

try
{
    sourceWithStudent.TransferStudent(
        duplicateStudent, targetWithStudent);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Помилка переведення: {ex.Message}");
}

Console.WriteLine(
    $"У вихідній групі: {sourceWithStudent.Students.Count}");

Console.WriteLine(
    $"У цільовій групі: {targetWithStudent.Students.Count}");

    // Перевірка конструктора групи зі списком студентів
List<Student> studentsList = new List<Student>
{
    student1,
    student2,
    student3
};

Group listGroup = new Group(studentsList);

Console.WriteLine("\nГрупа, створена зі списку студентів:");
listGroup.DisplayStudents();

Console.WriteLine($"Кількість студентів: {listGroup.Students.Count}");

studentsList.Clear();

Console.WriteLine(
    $"Кількість студентів у групі після очищення початкового списку: {listGroup.Students.Count}");