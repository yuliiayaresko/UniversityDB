using System;
using System.IO; 
using System.Linq;
using Microsoft.Extensions.Configuration; 

class Program
{
    static void Main(string[] args)
    {
       
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory()) 
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        IConfigurationRoot configuration = builder.Build();

       
        string connectionString = configuration.GetConnectionString("DefaultConnection");

       
        if (string.IsNullOrEmpty(connectionString))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("ПОМИЛКА: Не вдалося прочитати 'DefaultConnection' з appsettings.json.");
            Console.WriteLine("Переконайтеся, що файл appsettings.json існує та має правильний вміст.");
            Console.ResetColor();
            return;
        }
        Console.WriteLine("Рядок підключення успішно завантажено.");
        


        
        using (var uow = new UnitOfWork(connectionString)) 
        {
            try
            {
                
                Console.WriteLine("Створюємо нового студента 'Тарас Шевченко'...");
                var newStudentDto = new StudentCreationDto
                {
                    Login = "stud_shevchenko",
                    PasswordHash = "hash_kobzar_123",
                    FirstName = "Тарас",
                    LastName = "Шевченко",
                    Email = "t.shevchenko@uni.ua",
                    DateOfBirth = new DateTime(1814, 3, 9),
                    ProgramID = 1 
                };

                
                int newStudentId = uow.Students.CreateStudent(newStudentDto);
                Console.WriteLine($"Студента створено, ID: {newStudentId}");

                
                int freeSeats = uow.Enrollments.GetFreeSeats(sectionId: 2);
                Console.WriteLine($"Вільних місць на ООП (Секція 2): {freeSeats}");

                if (freeSeats > 0)
                {
                   
                    Console.WriteLine($"Реєструємо студента {newStudentId} на секцію 2...");
                    uow.Enrollments.EnrollStudentOnSection(newStudentId, sectionId: 2);
                    Console.WriteLine("Студента зареєстровано.");
                }

               
                uow.SaveChanges();
                Console.WriteLine("--- Транзакцію (Створення + Реєстрація) Збережено! ---");


               
                Console.WriteLine("\n--- Активні студенти (з View v_ActiveStudents) ---");
                
                var activeStudents = uow.Students.GetActiveStudents();
                foreach (var student in activeStudents)
                {
                    Console.WriteLine($" > ID: {student.StudentID}, ПІБ: {student.LastName} {student.FirstName}, GPA: {student.GPA}");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nПОМИЛKA: {ex.Message}");
                Console.WriteLine("УСІ ЗМІНИ ВІДКОЧЕНО (ROLLBACK).");
                Console.ResetColor();
            }
        }
    }
}