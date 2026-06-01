using NoSqlBenchmark.Database;
using System.Diagnostics;

namespace NoSqlBenchmark;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("--- Query Performance Test (Auto-Indexing) ---");

        string searchCity = "Port";
        int iterations = 5; 

        Console.WriteLine("\n[MongoDB] Starting search test...");
        var mongoService = new MongoDbService();

        for (int i = 1; i <= iterations; i++)
        {
            var sw = Stopwatch.StartNew();
            var results = await mongoService.SearchByCityAsync(searchCity);
            sw.Stop();

            Console.WriteLine($"Run {i}: {sw.ElapsedMilliseconds} ms (Found {results.Count} records)");
        }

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