using System;
using System.IO;
using System.Linq;
using System.Text; 
using Microsoft.Extensions.Configuration;
using Dapper;


class Program
{
    private static string _connectionString;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        IConfigurationRoot configuration = builder.Build();
        _connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(_connectionString))
        {
            SetColor(ConsoleColor.Red, "ПОМИЛКА: Не вдалося прочитати 'DefaultConnection' з appsettings.json.");
            return;
        }

        SetColor(ConsoleColor.Green, "--- Система Керування Університетом ---");
        RunMainMenuLoop(); 
    }

    private static void RunMainMenuLoop()
    {
        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\n--- ГОЛОВНЕ МЕНЮ ---");
            Console.WriteLine("1. Меню Студентських Операцій");
            Console.WriteLine("2. Меню Адміністрування");
            Console.WriteLine("9. Тест NoSQL vs SQL (Лабораторна)"); 
            Console.WriteLine("0. Вийти"); 
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RunStudentMenuLoop();
                    break;
                case "2":
                    RunAdminMenuLoop();
                    break;
                case "9":
                    new BenchmarkService(_connectionString).RunFullTest();
                    break;
                case "0":
                    isRunning = false;
                    SetColor(ConsoleColor.Cyan, "Дякуємо за роботу. До побачення!");
                    break;
                default:
                    SetColor(ConsoleColor.Yellow, "Невірна команда.");
                    break;
            }
        }
    }

    private static void RunStudentMenuLoop()
    {
        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\n--- Меню Студентських Операцій ---");
            Console.WriteLine("1. Переглянути список активних студентів");
            Console.WriteLine("2. Зареєструвати студента на курс");
            Console.WriteLine("3. Виставити оцінку студенту");
            Console.WriteLine("4. Перевірити вільні місця на секції");
            Console.WriteLine("5. Переглянути навантаження викладачів");
            Console.WriteLine("0. Повернутися до Головного меню");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": ListActiveStudents(); break;
                case "2": EnrollStudent(); break;
                case "3": SetStudentGrade(); break;
                case "4": CheckFreeSeats(); break;
                case "5": ListProfessorWorkload(); break;
                case "0": isRunning = false; break;
                default: SetColor(ConsoleColor.Yellow, "Невірна команда."); break;
            }
        }
    }

    private static void RunAdminMenuLoop()
    {
        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("\n--- Меню Адміністрування ---");
            Console.WriteLine("1. Створити Студента");
            Console.WriteLine("2. Створити Викладача");
            Console.WriteLine("3. Створити Факультет");
            Console.WriteLine("4. Створити Кафедру");
            Console.WriteLine("5. Створити Освітню Програму");
            Console.WriteLine("6. Створити Курс");
            Console.WriteLine("7. Створити Секцію (Потік)");
            Console.WriteLine("8. Видалити Користувача (Soft Delete)");
            Console.WriteLine("0. Повернутися до Головного меню");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": CreateNewStudent(); break;
                case "2": CreateNewProfessor(); break;
                case "3": CreateNewFaculty(); break;
                case "4": CreateNewDepartment(); break;
                case "5": CreateNewProgram(); break;
                case "6": CreateNewCourse(); break;
                case "7": CreateNewSection(); break;
                case "8": SoftDeleteUser(); break;
                case "0": isRunning = false; break;
                default: SetColor(ConsoleColor.Yellow, "Невірна команда."); break;
            }
        }
    }


    private static void ListActiveStudents()
    {
        Console.WriteLine("--- Список Активних Студентів ---");
        try
        {
            using (var uow = new UnitOfWork(_connectionString))
            {
                var students = uow.Students.GetActiveStudents();
                if (!students.Any())
                {
                    Console.WriteLine("Студентів не знайдено.");
                    return;
                }
                Console.WriteLine("{0,-5} | {1,-25} | {2,-15} | {3,-5}", "ID", "ПІБ", "Програма", "GPA");
                Console.WriteLine(new string('-', 55));
                foreach (var s in students)
                {
                    Console.WriteLine("{0,-5} | {1,-25} | {2,-15} | {3,-5}", s.StudentID, $"{s.LastName} {s.FirstName}", s.ProgramName.Substring(0, Math.Min(15, s.ProgramName.Length)), s.GPA);
                }
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void EnrollStudent()
    {
        Console.WriteLine("--- Реєстрація на Курс ---");
        try
        {
            Console.Write("Введіть ID студента: ");
            int studentId = int.Parse(Console.ReadLine());
            Console.Write("Введіть ID секції (SectionID): ");
            int sectionId = int.Parse(Console.ReadLine());
            using (var uow = new UnitOfWork(_connectionString))
            {
                uow.Enrollments.EnrollStudentOnSection(studentId, sectionId);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Студента {studentId} зареєстровано на секцію {sectionId}.");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void SetStudentGrade()
    {
        Console.WriteLine("--- Виставлення Оцінки ---");
        try
        {
            Console.Write("Введіть ID студента: ");
            int studentId = int.Parse(Console.ReadLine());
            Console.Write("Введіть ID секції: ");
            int sectionId = int.Parse(Console.ReadLine());
            Console.Write("Введіть оцінку (напр., 95.5): ");
            decimal grade = decimal.Parse(Console.ReadLine());
            using (var uow = new UnitOfWork(_connectionString))
            {
                uow.Enrollments.SetStudentGrade(studentId, sectionId, grade);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Оцінку {grade} виставлено.");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void CheckFreeSeats()
    {
        Console.WriteLine("--- Перевірка Вільних Місць ---");
        try
        {
            Console.Write("Введіть ID секції: ");
            int sectionId = int.Parse(Console.ReadLine());
            using (var uow = new UnitOfWork(_connectionString))
            {
                int freeSeats = uow.Enrollments.GetFreeSeats(sectionId);
                SetColor(ConsoleColor.Cyan, $"На секції {sectionId} залишилось {freeSeats} вільних місць.");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void ListProfessorWorkload()
    {
        Console.WriteLine("--- Навантаження Викладачів ---");
        try
        {
            using (var uow = new UnitOfWork(_connectionString))
            {
                var workload = uow.Transaction.Connection.Query<ProfessorWorkloadDto>("SELECT * FROM v_ProfessorWorkload", transaction: uow.Transaction);
                Console.WriteLine("{0,-25} | {1,-10} | {2,-8} | {3,-8}", "Викладач", "Семестр", "Секцій", "Студентів");
                Console.WriteLine(new string('-', 60));
                foreach (var w in workload)
                {
                    Console.WriteLine("{0,-25} | {1,-10} | {2,-8} | {3,-8}", $"{w.LastName} {w.FirstName}", w.Semester, w.TotalSections, w.TotalStudentsEnrolled);
                }
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void CreateNewStudent()
    {
        Console.WriteLine("--- Створення Нового Студента ---");
        try
        {
            var dto = new StudentCreationDto();
            Console.Write("Введіть логін: "); dto.Login = Console.ReadLine();
            Console.Write("Введіть ім'я: "); dto.FirstName = Console.ReadLine();
            Console.Write("Введіть прізвище: "); dto.LastName = Console.ReadLine();
            Console.Write("Введіть Email: "); dto.Email = Console.ReadLine();
            Console.Write("Введіть ProgramID (напр., 1): "); dto.ProgramID = int.Parse(Console.ReadLine());
            dto.PasswordHash = "hash_default"; 
            dto.DateOfBirth = new DateTime(2005, 1, 1); 

            using (var uow = new UnitOfWork(_connectionString))
            {
                int newId = uow.Students.CreateStudent(dto);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Студента '{dto.FirstName}' створено з ID: {newId}");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void CreateNewProfessor()
    {
        Console.WriteLine("--- Створення Нового Викладача ---");
        try
        {
            var dto = new ProfessorCreationDto();
            Console.Write("Введіть логін: "); dto.Login = Console.ReadLine();
            Console.Write("Введіть ім'я: "); dto.FirstName = Console.ReadLine();
            Console.Write("Введіть прізвище: "); dto.LastName = Console.ReadLine();
            Console.Write("Введіть Email: "); dto.Email = Console.ReadLine();
            Console.Write("Введіть DepartmentID: "); dto.DepartmentID = int.Parse(Console.ReadLine());
            dto.PasswordHash = "hash_default_prof"; // Пароль-заглушка

            using (var uow = new UnitOfWork(_connectionString))
            {
                int newId = uow.Professors.CreateProfessor(dto);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Викладача '{dto.FirstName}' створено з ID: {newId}");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void CreateNewFaculty()
    {
        Console.WriteLine("--- Створення Факультету ---");
        try
        {
            Console.Write("Введіть назву факультету: ");
            string name = Console.ReadLine();
            using (var uow = new UnitOfWork(_connectionString))
            {
                int newId = uow.Faculties.CreateFaculty(name);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Факультет '{name}' створено з ID: {newId}");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void CreateNewDepartment()
    {
        Console.WriteLine("--- Створення Кафедри ---");
        try
        {
            Console.Write("Введіть назву кафедри: ");
            string name = Console.ReadLine();
            Console.Write("Введіть FacultyID (до якого факультету належить): ");
            int facultyId = int.Parse(Console.ReadLine());
            using (var uow = new UnitOfWork(_connectionString))
            {
                int newId = uow.Departments.CreateDepartment(name, facultyId);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Кафедру '{name}' створено з ID: {newId}");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void CreateNewProgram()
    {
        Console.WriteLine("--- Створення Освітньої Програми ---");
        try
        {
            Console.Write("Введіть назву програми: ");
            string name = Console.ReadLine();
            Console.Write("Введіть DepartmentID (до якої кафедри належить): ");
            int departmentId = int.Parse(Console.ReadLine());
            using (var uow = new UnitOfWork(_connectionString))
            {
                int newId = uow.Programs.CreateProgram(name, departmentId);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Програму '{name}' створено з ID: {newId}");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void CreateNewCourse()
    {
        Console.WriteLine("--- Створення Курсу ---");
        try
        {
            Console.Write("Введіть назву курсу: ");
            string name = Console.ReadLine();
            Console.Write("Введіть к-сть кредитів: ");
            int credits = int.Parse(Console.ReadLine());
            Console.Write("Введіть ProgramID (до якої програми належить): ");
            int programId = int.Parse(Console.ReadLine());
            using (var uow = new UnitOfWork(_connectionString))
            {
                int newId = uow.Courses.CreateCourse(name, credits, programId);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Курс '{name}' створено з ID: {newId}");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void CreateNewSection()
    {
        Console.WriteLine("--- Створення Секції (Потоку) ---");
        try
        {
            Console.Write("Введіть CourseID: ");
            int courseId = int.Parse(Console.ReadLine());
            Console.Write("Введіть ProfessorID: ");
            int professorId = int.Parse(Console.ReadLine());
            Console.Write("Введіть семестр (напр., 'Осінь 2024'): ");
            string semester = Console.ReadLine();
            Console.Write("Введіть рік: ");
            int year = int.Parse(Console.ReadLine());
            Console.Write("Введіть макс. к-сть місць: ");
            int capacity = int.Parse(Console.ReadLine());

            using (var uow = new UnitOfWork(_connectionString))
            {
                int newId = uow.Sections.CreateSection(courseId, professorId, semester, year, capacity);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Секцію створено з ID: {newId}");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }

    private static void SoftDeleteUser()
    {
        Console.WriteLine("--- 'М'яке' Видалення Користувача ---");
        try
        {
            Console.Write("Введіть ID користувача (UserID), якого треба видалити: ");
            int userId = int.Parse(Console.ReadLine());
            Console.Write("Введіть ID адміністратора (напр., 1): ");
            int adminId = int.Parse(Console.ReadLine());
            using (var uow = new UnitOfWork(_connectionString))
            {
                
                uow.Students.SoftDeleteUser(userId, adminId);
                uow.SaveChanges();
                SetColor(ConsoleColor.Green, $"УСПІХ! Користувача {userId} позначено як видаленого.");
            }
        }
        catch (Exception ex) { HandleError(ex); }
    }



    private static void HandleError(Exception ex)
    {
        if (ex.InnerException != null)
        {
            SetColor(ConsoleColor.Red, $"\nПОМИЛКА (SQL): {ex.InnerException.Message}");
        }
        else
        {
            SetColor(ConsoleColor.Red, $"\nПОМИЛКА (C#): {ex.Message}");
        }
        SetColor(ConsoleColor.DarkGray, "Усі зміни для цієї операції було відкочено (Rollback).");
    }

    private static void SetColor(ConsoleColor color, string message)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}