
var c1 = new PersonClass { Name = "Oz", Age = 1 };
var c2 = new PersonClass { Name = "Oz", Age = 1 };

var r1 = new PersonRecord("Oz", 1);
var r2 = new PersonRecord("Oz", 1);

Console.WriteLine(c1 == c2); // False: Reference equality
Console.WriteLine(r1 == r2); // True: Value equality

// C# lets record types override how equality works —
// so the comparison logic is different even though both are heap-allocated.

// Mutability:

var r2_1 = r1 with { Age = 2643 };
Console.WriteLine(r2_1.Age);

// Deconstruction and Positional Syntax:
var person = new PersonRecord("Oz", 0);
var (n, a) = person;  // Deconstructs automatically
Console.WriteLine($"Name: {n} | Age: {a}");

internal class PersonClass
{
    public required string Name { get; set; }
    public int Age { get; set; }
}

internal record PersonRecord (string Name, int Age);