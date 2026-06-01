using MongoDB.Driver;
using NoSqlBenchmark.Models;

namespace NoSqlBenchmark.Database;

public class MongoDbService
{
    private readonly IMongoCollection<UserProfile> _usersCollection;

    public MongoDbService()
    {
        var client = new MongoClient("mongodb://localhost:27017/?directConnection=true&w=majority");
        var database = client.GetDatabase("BenchmarkDb");
        _usersCollection = database.GetCollection<UserProfile>("Users");
    }

    public async Task InsertUsersBulkAsync(List<UserProfile> users)
    {
        await _usersCollection.DeleteManyAsync(Builders<UserProfile>.Filter.Empty);

        await _usersCollection.InsertManyAsync(users);
    }
}