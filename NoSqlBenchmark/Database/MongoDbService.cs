using MongoDB.Driver;
using NoSqlBenchmark.Models;

namespace NoSqlBenchmark.Database;

public class MongoDbService
{
    private readonly IMongoCollection<UserProfile> _usersCollection;

    public MongoDbService()
    {
        var client = new MongoClient("mongodb://localhost:27017");
        var database = client.GetDatabase("BenchmarkDb");
        _usersCollection = database.GetCollection<UserProfile>("Users");
    }

    public async Task InsertUsersBulkAsync(List<UserProfile> users)
    {
        await _usersCollection.DeleteManyAsync(Builders<UserProfile>.Filter.Empty);

        await _usersCollection.InsertManyAsync(users);
    }

    public async Task<List<UserProfile>> SearchByCityAsync(string city)
    {
        var filter = Builders<UserProfile>.Filter.Eq(u => u.Location.City, city);

        return await _usersCollection.Find(filter).ToListAsync();
    }
}