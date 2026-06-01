using Raven.Client.Documents;
using NoSqlBenchmark.Models;

namespace NoSqlBenchmark.Database;

public class RavenDbService
{
    private readonly IDocumentStore _store;

    public RavenDbService()
    {
        _store = new DocumentStore
        {
            Urls = new[] { "http://localhost:8080" },
            Database = "BenchmarkDb"
        };
        _store.Initialize(); 
    }

    public void InsertUsersBulk(List<UserProfile> users)
    {
        using var bulkInsert = _store.BulkInsert();

        foreach (var user in users)
        {
            bulkInsert.Store(user);
        }
    }

    public List<UserProfile> SearchByCity(string city)
    {
        using var session = _store.OpenSession();

        return session.Query<UserProfile>()
                      .Where(u => u.Location.City == city)
                      .ToList();
    }
}