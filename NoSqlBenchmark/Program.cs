using NoSqlBenchmark.Generators;
using NoSqlBenchmark.Database;
using System.Diagnostics; // Бібліотека для секундоміра
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace NoSqlBenchmark;

class Program
{
    // Робимо метод асинхронним, бо MongoDB використовує async/await
    static async Task Main(string[] args)
    {
        // Вказуємо MongoDB використовувати стандартний формат для Guid
        //BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

        Console.WriteLine("1. Генеруємо 50 000 користувачів...");
        var users = DataGenerator.GenerateUsers(50000);
        Console.WriteLine("Дані згенеровано успішно!\n");

        // --- Тестуємо MongoDB ---
        Console.WriteLine("2. Підключаємось до MongoDB...");
        var mongoService = new MongoDbService();
        var mongoStopwatch = Stopwatch.StartNew(); // Запускаємо секундомір

        await mongoService.InsertUsersBulkAsync(users);

        mongoStopwatch.Stop(); // Зупиняємо секундомір
        Console.WriteLine($"[MongoDB] Масовий запис: {mongoStopwatch.ElapsedMilliseconds} мс\n");

        // --- Тестуємо RavenDB ---
        Console.WriteLine("3. Підключаємось до RavenDB...");
        var ravenService = new RavenDbService();
        var ravenStopwatch = Stopwatch.StartNew();

        ravenService.InsertUsersBulk(users);

        ravenStopwatch.Stop();
        Console.WriteLine($"[RavenDB] Масовий запис: {ravenStopwatch.ElapsedMilliseconds} мс\n");

        Console.WriteLine("Тестування завершено! Натисніть будь-яку клавішу...");
        Console.ReadKey();
    }
}