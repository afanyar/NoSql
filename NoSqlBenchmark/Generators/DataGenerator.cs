using Bogus;
using NoSqlBenchmark.Models; // Підключаємо наші моделі
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoSqlBenchmark.Generators;

public class DataGenerator
{
    // Метод, який повертатиме список згенерованих користувачів
    public static List<UserProfile> GenerateUsers(int count)
    {
        // Налаштовуємо генератор адрес
        var addressFaker = new Faker<Address>()
            .RuleFor(a => a.City, f => f.Address.City())
            .RuleFor(a => a.Street, f => f.Address.StreetName())
            .RuleFor(a => a.ZipCode, f => f.Address.ZipCode());

        // Налаштовуємо генератор користувачів
        var userFaker = new Faker<UserProfile>()
            .RuleFor(u => u.Id, f => Guid.NewGuid().ToString())
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.Email, (f, u) => f.Internet.Email(u.FirstName, u.LastName))
            // Використовуємо addressFaker для створення вкладеної адреси
            .RuleFor(u => u.Location, f => addressFaker.Generate());

        // Генеруємо вказану кількість записів
        return userFaker.Generate(count);
    }
}
