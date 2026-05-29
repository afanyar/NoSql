using Raven.Client.Documents;
using NoSqlBenchmark.Models;

namespace NoSqlBenchmark.Database;

public class RavenDbService
{
    private readonly IDocumentStore _store;

    public RavenDbService()
    {
        // Налаштовуємо підключення до локальної RavenDB (стандартний порт 8080)
        _store = new DocumentStore
        {
            Urls = new[] { "http://localhost:8080" },
            Database = "BenchmarkDb"
        };
        _store.Initialize(); // Обов'язковий крок для RavenDB
    }

    public void InsertUsersBulk(List<UserProfile> users)
    {
        // Відкриваємо спеціальний швидкісний потік для запису
        using var bulkInsert = _store.BulkInsert();

        foreach (var user in users)
        {
            // Це не записує по одному, а накопичує в пам'яті і відправляє великими порціями
            bulkInsert.Store(user);
        }
        // Коли блок using завершується, дані остаточно фіксуються в базі
    }

    // Пошук за містом
    public List<UserProfile> SearchByCity(string city)
    {
        // Відкриваємо сесію для читання даних
        using var session = _store.OpenSession();

        // Використовуємо звичайний LINQ для пошуку
        return session.Query<UserProfile>()
                      .Where(u => u.Location.City == city)
                      .ToList();
    }
}