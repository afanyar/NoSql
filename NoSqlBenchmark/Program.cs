using NoSqlBenchmark.Database;
using System.Diagnostics;

namespace NoSqlBenchmark;

class Program
{
    static async Task Main(string[] args)
    {
        // Ми більше не генеруємо і не записуємо нові дані, 
        // адже вони вже збережені в базах з минулого запуску.
        /*
        Console.WriteLine("Generating 50,000 users...");
        var users = DataGenerator.GenerateUsers(50000);
        
        var mongoInsertService = new MongoDbService();
        await mongoInsertService.InsertUsersBulkAsync(users);
        
        var ravenInsertService = new RavenDbService();
        ravenInsertService.InsertUsersBulk(users);
        */

        Console.WriteLine("--- Query Performance Test (Auto-Indexing) ---");

        // Шукаємо місто "Port" (Bogus часто використовує це слово в англійських назвах)
        string searchCity = "Port";
        int iterations = 5; // Скільки разів виконати один і той самий запит

        // --- Тестуємо MongoDB ---
        Console.WriteLine("\n[MongoDB] Starting search test...");
        var mongoService = new MongoDbService();

        for (int i = 1; i <= iterations; i++)
        {
            var sw = Stopwatch.StartNew();
            var results = await mongoService.SearchByCityAsync(searchCity);
            sw.Stop();

            Console.WriteLine($"Run {i}: {sw.ElapsedMilliseconds} ms (Found {results.Count} records)");
        }

        // --- Тестуємо RavenDB ---
        Console.WriteLine("\n[RavenDB] Starting search test...");
        var ravenService = new RavenDbService();

        for (int i = 1; i <= iterations; i++)
        {
            var sw = Stopwatch.StartNew();
            var results = ravenService.SearchByCity(searchCity);
            sw.Stop();

            Console.WriteLine($"Run {i}: {sw.ElapsedMilliseconds} ms (Found {results.Count} records)");
        }

        Console.WriteLine("\nTest finished. Press any key to exit...");
        Console.ReadKey();
    }
}