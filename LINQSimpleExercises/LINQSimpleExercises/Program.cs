using System.Security.Cryptography.X509Certificates;

List<int> numbers =
[
  12, 45, 23, 67, 12, 89, 34, 56, 23, 78,
  90, 45, 11, 34, 67, 100, 5, 18, 56, 42
];
List<string> cities =
[
  "Vienna", "Graz", "Linz", "Salzburg",
  "Innsbruck", "Graz", "Wels", "Vienna",
  "Klagenfurt", "Steyr", "Linz", "Bregenz",
  "Villach", "Wels", "Salzburg"
];
var students = new[]
{
  new { Id = 1, Name = "Anna", Class = "4AHIT", Age = 18, Grade = 1 },
  new { Id = 2, Name = "Ben", Class = "4BHIT", Age = 17, Grade = 3 },
  new { Id = 3, Name = "Clara", Class = "4AHIT", Age = 18, Grade = 2 },
  new { Id = 4, Name = "David", Class = "3AHIT", Age = 16, Grade = 4 },
  new { Id = 5, Name = "Emma", Class = "4BHIT", Age = 19, Grade = 1 },
  new { Id = 6, Name = "Felix", Class = "3AHIT", Age = 17, Grade = 5 },
  new { Id = 7, Name = "Greta", Class = "4AHIT", Age = 17, Grade = 2 },
  new { Id = 8, Name = "Henry", Class = "3BHIT", Age = 16, Grade = 3 },
  new { Id = 9, Name = "Ida", Class = "4BHIT", Age = 18, Grade = 1 },
  new { Id = 10, Name = "Jonas", Class = "3AHIT", Age = 17, Grade = 4 },
  new { Id = 11, Name = "Klara", Class = "3BHIT", Age = 16, Grade = 2 },
  new { Id = 12, Name = "Lukas", Class = "4AHIT", Age = 19, Grade = 3 },
  new { Id = 13, Name = "Mia", Class = "4BHIT", Age = 18, Grade = 2 },
  new { Id = 14, Name = "Noah", Class = "3BHIT", Age = 17, Grade = 5 },
  new { Id = 15, Name = "Olivia", Class = "4AHIT", Age = 18, Grade = 1 },
  new { Id = 16, Name = "Paul", Class = "3AHIT", Age = 16, Grade = 3 }
};

// 2.1 Filtering
// 2.1.1 Where
numbers
    .Where(x => x > 10)
    .Where(x => x % 2 == 0)
    .ToList()
    .ForEach(Console.WriteLine);

students
  .Where(x => x.Class == "4AHIT")
  .Where(x => x.Grade is 1 or 2)
  .ToList()
  .ForEach(Console.WriteLine);

// 2.1.2 Distinct
numbers
  .Distinct()
  .ToList()
  .ForEach(Console.WriteLine);

cities
  .Distinct()
  .ToList()
  .ForEach(Console.WriteLine);

// 2.1.3 Skip, Take
numbers
  .Skip(5)
  .Take(7)
  .ToList()
  .ForEach(Console.WriteLine);

cities
  .Skip(3)
  .Take(5)
  .ToList()
  .ForEach(Console.WriteLine);

// 2.1.4 Combination
numbers
  .Where(x => x > 20)
  .Distinct()
  .Take(5)
  .ToList()
  .ForEach(Console.WriteLine);

cities
  .Distinct()
  .Skip(2)
  .Take(4)
  .ToList()
  .ForEach(Console.WriteLine);

// 2.2 Changing Types
// 2.2.1 Select
numbers
  .Select(x => $"Number:{x}")
  .ToList()
  .ForEach(Console.WriteLine);

var newstudents = students.Select(x => new
{
  x.Name,
  x.Class,
  Passed = x.Grade <= 4
}).ToList();
foreach (var student in newstudents)
{
  Console.WriteLine($"{student.Name} {student.Class} Passed: {student.Passed}");
}

// 2.3 Sorting
// 2.3.1 Order
numbers
  .Order()
  .ToList()
  .ForEach(Console.WriteLine);

cities
  .Order()
  .ToList()
  .ForEach(Console.WriteLine);

// 2.3.2 OrderBy, OrderByDescending
var orderedagestudents = students.OrderBy(x => x.Age);
foreach (var student in orderedagestudents)
{
  Console.WriteLine($"{student.Name} Age: {student.Age}");
}

var orderedgradestudents = students.OrderByDescending(x => x.Grade);
foreach (var student in orderedgradestudents)
{
  Console.WriteLine($"{student.Name} Grade: {student.Grade}");
}

// 2.3.3 ThenBy, ThenByDescending
var orderedclassnamestudents = students.OrderBy(x => x.Class).ThenBy(x => x.Name);
foreach (var student in orderedclassnamestudents)
{
  Console.WriteLine($"{student.Name} {student.Class}");
}

students
  .OrderBy(x => x.Class)
  .ThenBy(x => x.Name)
  .ToList()
  .ForEach(Console.WriteLine);

students
  .OrderBy(x => x.Class)
  .ThenByDescending(x => x.Grade)
  .ToList()
  .ForEach(Console.WriteLine);

// 2.3.4 Reverse
cities.Reverse();
foreach (string city in cities)
{
  Console.WriteLine(city);
}

var reversedorderednumbers = numbers.Order().Reverse();
var reversedordereddescendingnumbers = numbers.OrderDescending().Reverse();
Console.WriteLine("Ascending:");
foreach (int number in reversedorderednumbers)
{
  Console.WriteLine(number);
}
Console.WriteLine("Descending:");
foreach (int number in reversedordereddescendingnumbers)
{
  Console.WriteLine(number);
}

// 2.4 Selecting Individual Elements
// 2.4.1 First, Last
int first = numbers.FirstOrDefault(n => n > 50);
int last = numbers.LastOrDefault(n => n > 50);
Console.WriteLine($"Last: {last}");
Console.WriteLine($"First: {first}");

var firststudent = students.FirstOrDefault(x => x.Grade == 1);
var laststudent = students.LastOrDefault(x => x.Grade == 1);
if (firststudent != null && laststudent != null)
{
  Console.WriteLine($"First Student: {firststudent.Name} {firststudent.Grade}");
  Console.WriteLine($"Last Student: {laststudent.Name} {laststudent.Grade}");
}

// 2.4.2 Single
Console.WriteLine(students.SingleOrDefault(x => x.Id == 10));
Console.WriteLine(students.SingleOrDefault(x => x.Name == "Emma"));

// 2.5 Calculating Values
// 2.5.1 Average, Count, Max, Min, Sum
Console.WriteLine($"Average: {numbers.Average()}");
Console.WriteLine($"Count: {numbers.Count()}");
Console.WriteLine($"Max: {numbers.Max()}");
Console.WriteLine($"Min: {numbers.Min()}");
Console.WriteLine($"Sum: {numbers.Sum()}");

Console.WriteLine($"Average Grade: {students.Average(x => x.Grade)}");
Console.WriteLine($"Best Grade: {students.Min(x => x.Grade)}");
Console.WriteLine($"Worst Grade: {students.Max(x => x.Grade)}");
Console.WriteLine($"Number of Students: {students.Count()}");

// 2.5.2 Aggregation with Lambda Expressions
Console.WriteLine($"All Students Ages sum: {students.Sum(x => x.Age)}");
Console.WriteLine($"Average Age of Students: {students.Average(x => x.Age)}");
Console.WriteLine($"How many Students have 1 or 2 Grade: " +
  $"{students.Count(x => x.Grade is 2 or 1)}");
Console.WriteLine($"Ältester in 4ABHIT: {students.Max(x => x.Age)}");

// 2.6 Evaluating Entire Collections
// 2.6.1 All
Console.WriteLine($"All numbers in numbers are positive: {numbers.TrueForAll(x => x > 0)}");
Console.WriteLine(
    $"All Students in 4AHIT passed: " +
    $"{students.Where(x => x.Class == "4AHIT").All(x => x.Grade <= 4)}"
);

// 2.6.2 Any
Console.WriteLine($"numbers contains atleast one number greater than 95: {numbers.Any(x => x > 95)}");
Console.WriteLine($"At least one Student in 3BHIT failed: {students.Where(x => x.Class == "3BHIT")
  .Any(x => x.Grade == 5)}");

// 2.7 Changing Collection Types
// 2.7.1 ToList, ToArray
var allevennumbers = numbers.Where(x => (x % 2) == 0).ToList();
Console.Write("All even numbers: ");
foreach(int i  in allevennumbers)
{
  Console.Write($"{i} ");
}

Console.WriteLine();

string[] studentnames4AHIT = students.Where(x => x.Class == "4AHIT").Select(x => x.Name).ToArray();
Console.Write("All students names 4AHIT: ");
foreach (string i in studentnames4AHIT)
{
  Console.Write($"{i}, ");
}

// 2.8 Dictionaries and Grouping
// 2.8.1 GroupBy
students
    .GroupBy(x => x.Class)
    .ToList()
    .ForEach(g =>
    {
      Console.WriteLine($"\nKlasse: {g.Key}");

      g.ToList().ForEach(x => Console.WriteLine(x.Name));
    });

numbers
  .GroupBy(x => (x % 2) == 0)
  .ToList()
  .ForEach(g =>
  {
    Console.WriteLine($"Gerade Zahlen: {g.Key}");

    g.ToList().ForEach(x => Console.WriteLine(x));
  });

// 2.8.2 ToDictionary
var studentsIdName = students.ToDictionary(x => x.Id, x => x.Name);
studentsIdName.TryGetValue(7, out string? nameid7);
Console.WriteLine($"Student with id 7: {nameid7}");

var studentsIdStudent = students.ToDictionary(x => x.Id, x => new
{
  x.Name,
  x.Id,
  x.Age,
  x.Class,
  x.Grade,
});
studentsIdStudent.TryGetValue(12, out var studentid12);
Console.WriteLine($"Student with id 12: Name: {studentid12?.Name}, Id: {studentid12?.Id}, " +
  $"Age: {studentid12?.Age}, Class: {studentid12?.Class}, Grade: {studentid12?.Grade}");
