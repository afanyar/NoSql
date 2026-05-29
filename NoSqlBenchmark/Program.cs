using NoSqlBenchmark.Generators;

namespace NoSqlBenchmark;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Починаємо генерацію тестових даних...");

        // Генеруємо поки що тільки 5 користувачів, щоб просто подивитись на результат
        var testUsers = DataGenerator.GenerateUsers(5);

        // Виводимо результат у консоль
        foreach (var user in testUsers)
        {
            Console.WriteLine($"- {user.FirstName} {user.LastName}");
            Console.WriteLine($"  Email: {user.Email}");
            Console.WriteLine($"  City: {user.Location.City}, {user.Location.Street} str.");
            Console.WriteLine(); // Порожній рядок для краси
        }

        Console.WriteLine("Генерація успішна! Натисніть будь-яку клавішу...");
        Console.ReadKey();
    }
}