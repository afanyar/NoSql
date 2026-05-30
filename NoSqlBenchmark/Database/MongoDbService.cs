using MongoDB.Driver;
using NoSqlBenchmark.Models;

namespace NoSqlBenchmark.Database;

public class MongoDbService
{
    private readonly IMongoCollection<UserProfile> _usersCollection;

    public MongoDbService()
    {
        // Підключаємось до локальної MongoDB (стандартний порт 27017)
        //var client = new MongoClient("mongodb://localhost:27017");

        // Тепер ми перелічуємо всі три порти і вказуємо назву кластера replicaSet=rs0
        var client = new MongoClient("mongodb://localhost:27017/?directConnection=true&w=majority");
        var database = client.GetDatabase("BenchmarkDb");
        _usersCollection = database.GetCollection<UserProfile>("Users");
    }

    public async Task InsertUsersBulkAsync(List<UserProfile> users)
    {
        // Очищаємо колекцію перед тестом (щоб результати були чистими)
        await _usersCollection.DeleteManyAsync(Builders<UserProfile>.Filter.Empty);

        // Масовий запис усіх згенерованих даних
        await _usersCollection.InsertManyAsync(users);
    }
}