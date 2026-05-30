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

        Console.WriteLine("1. Generating 50 000 users...");
        var users = DataGenerator.GenerateUsers(50000);
        Console.WriteLine("Generated successfully!\n");

        // --- Тестуємо MongoDB ---
        Console.WriteLine("2. Connecting to MongoDB...");
        var mongoService = new MongoDbService();
        var mongoStopwatch = Stopwatch.StartNew(); // Запускаємо секундомір

        await mongoService.InsertUsersBulkAsync(users);

        mongoStopwatch.Stop(); // Зупиняємо секундомір
        Console.WriteLine($"[MongoDB] Full registration: {mongoStopwatch.ElapsedMilliseconds} ms\n");

        // --- Тестуємо RavenDB ---
        Console.WriteLine("3. Connecting to RavenDB...");
        var ravenService = new RavenDbService();
        var ravenStopwatch = Stopwatch.StartNew();

        ravenService.InsertUsersBulk(users);

        ravenStopwatch.Stop();
        Console.WriteLine($"[RavenDB] Full registration: {ravenStopwatch.ElapsedMilliseconds} ms\n");

        Console.WriteLine("Testing is finished!");
        Console.ReadKey();
    }
}