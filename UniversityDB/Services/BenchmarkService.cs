using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Dapper;
using Microsoft.Data.SqlClient;
using MongoDB.Bson;
using MongoDB.Driver;
using StackExchange.Redis; 

public class BenchmarkService
{
    private string _sqlConnectionString;
    private string _mongoConnectionString = "mongodb://localhost:27017";

    public BenchmarkService(string sqlConnString)
    {
        _sqlConnectionString = sqlConnString;
    }

    public void RunFullTest()
    {
        Console.WriteLine("\n=== ПОЧАТОК БЕНЧМАРКУ: SQL vs NoSQL ===");

        Console.WriteLine("1. Генерація насичених даних...");
        int studentId = SetupData(itemsCount: 50); 
        if (studentId == 0) return;

        int iterations = 500; 

        Console.WriteLine($"\n2. Тестування SQL (читання з 3 JOIN-ами, {iterations} разів)...");
        long sqlTime = MeasureSqlRead(studentId, iterations);
        Console.WriteLine($"   SQL Середній час: {sqlTime} ticks");

        Console.WriteLine($"\n3. Тестування MongoDB (читання 1 документу, {iterations} разів)...");
        long mongoTime = MeasureMongoRead(studentId, iterations);
        Console.WriteLine($"   Mongo Середній час: {mongoTime} ticks");

        // 3. ВИСНОВОК
        Console.WriteLine("\n=== РЕЗУЛЬТАТ ===");
        if (mongoTime < sqlTime)
        {
            double ratio = (double)sqlTime / mongoTime;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"MongoDB швидша у {ratio:F2} разів!");
        }
        else
        {
            Console.WriteLine("Швидкість однакова або SQL швидший (перевірте індекси).");
        }
        Console.ResetColor();

        RunRedisDemo();
    }

    private int SetupData(int itemsCount)
    {
        using (var conn = new SqlConnection(_sqlConnectionString))
        {
            int studentId = conn.QueryFirstOrDefault<int>("SELECT TOP 1 StudentID FROM Students");
            if (studentId == 0) { Console.WriteLine("Немає студентів у базі!"); return 0; }

            conn.Execute("DELETE FROM StudentSkills WHERE StudentID = @Id", new { Id = studentId });
            conn.Execute("DELETE FROM StudentProjects WHERE StudentID = @Id", new { Id = studentId });
            conn.Execute("DELETE FROM StudentSocials WHERE StudentID = @Id", new { Id = studentId });

            var skills = new List<string>();
            var projects = new List<BsonDocument>();

            for (int i = 0; i < itemsCount; i++)
            {
                conn.Execute("INSERT INTO StudentSkills (StudentID, SkillName) VALUES (@Id, @N)", new { Id = studentId, N = $"Skill #{i}" });
                conn.Execute("INSERT INTO StudentProjects (StudentID, ProjectName, Year) VALUES (@Id, @N, 2024)", new { Id = studentId, N = $"Project #{i}" });
                conn.Execute("INSERT INTO StudentSocials (StudentID, NetworkName, Link) VALUES (@Id, 'GitHub', 'url')", new { Id = studentId });

                skills.Add($"Skill #{i}");
                projects.Add(new BsonDocument { { "Name", $"Project #{i}" }, { "Year", 2024 } });
            }

            var client = new MongoClient(_mongoConnectionString);
            var db = client.GetDatabase("UniversityNoSQL");
            var collection = db.GetCollection<BsonDocument>("Portfolios");

            collection.DeleteOne(Builders<BsonDocument>.Filter.Eq("StudentSQLId", studentId));

            var doc = new BsonDocument
            {
                { "StudentSQLId", studentId },
                { "LastUpdated", DateTime.Now },
                { "Skills", new BsonArray(skills) },       
                { "Projects", new BsonArray(projects) },   
                { "Socials", new BsonDocument { { "GitHub", "url" }, { "LinkedIn", "url" } } }
            };
            collection.InsertOne(doc);

            return studentId;
        }
    }

    private long MeasureSqlRead(int studentId, int iterations)
    {
        using (var conn = new SqlConnection(_sqlConnectionString))
        {
            conn.Open();
            conn.Query("SELECT * FROM Students WHERE StudentID = @Id", new { Id = studentId });

            var sw = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                string sql = @"
                    SELECT S.LastName, Sk.SkillName, P.ProjectName, Soc.Link
                    FROM Students S
                    LEFT JOIN StudentSkills Sk ON S.StudentID = Sk.StudentID
                    LEFT JOIN StudentProjects P ON S.StudentID = P.StudentID
                    LEFT JOIN StudentSocials Soc ON S.StudentID = Soc.StudentID
                    WHERE S.StudentID = @Id";
                var result = conn.Query(sql, new { Id = studentId }).ToList();
            }
            sw.Stop();
            return sw.ElapsedTicks / iterations;
        }
    }

    private long MeasureMongoRead(int studentId, int iterations)
    {
        var client = new MongoClient(_mongoConnectionString);
        var collection = client.GetDatabase("UniversityNoSQL").GetCollection<BsonDocument>("Portfolios");

        var sw = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            var filter = Builders<BsonDocument>.Filter.Eq("StudentSQLId", studentId);
            var result = collection.Find(filter).FirstOrDefault();
        }
        sw.Stop();
        return sw.ElapsedTicks / iterations;
    }

    private void RunRedisDemo()
    {
        Console.WriteLine("\n--- ПУНКТ 6: Демонстрація Redis (Key-Value) ---");
        try
        {
           
            var redis = ConnectionMultiplexer.Connect("localhost");
            var db = redis.GetDatabase();

            string key = "Section_101_FreeSeats";

            db.StringSet(key, 25);
            Console.WriteLine($"1. Записали в Redis: {key} = 25");

            db.StringDecrement(key);
            Console.WriteLine("2. Студент зареєструвався (Decrement).");

            string val = db.StringGet(key);
            Console.WriteLine($"3. Прочитали з Redis (миттєво): {key} = {val}");
        }
        catch (Exception)
        {
            Console.WriteLine("Redis сервер не знайдено (локально). Але код реалізовано.");
            Console.WriteLine("Аргументація: Redis ідеальний для лічильників вільних місць у реальному часі.");
        }
    }
}