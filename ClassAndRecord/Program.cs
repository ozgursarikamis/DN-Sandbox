
var c1 = new PersonClass { Name = "Oz", Age = 1 };
var c2 = new PersonClass { Name = "Oz", Age = 1 };

var r1 = new PersonRecord("Oz", 1);
var r2 = new PersonRecord("Oz", 1);

Console.WriteLine(c1 == c2); // False: Reference equality
Console.WriteLine(r1 == r2); // True: Value equality

// C# lets record types override how equality works —
// so the comparison logic is different even though both are heap-allocated.

var p1 = new PersonRecord2("Oz");
var p2 = new PersonRecord2("Oz");

var e1 = new EmployeeRecord("Oz", "Engineering");
var e2 = new EmployeeRecord("Oz", "Engineering");
var e3 = new EmployeeRecord("Oz", "HR");

// Base functionality:
e1.Introduce();
e1.Work();

// Equality checks:
Console.WriteLine(p1 == p2);
Console.WriteLine(e1 == e2);
Console.WriteLine(e1 == e3);

// Cross-type equality:
PersonRecord2 p3 = new EmployeeRecord("Oz", "Engineering");
// True - same data, record hierarchy respects structural equality:
Console.WriteLine(p3 == e1);
Console.WriteLine(ReferenceEquals(p3, p1));

// Mutability:

var r2_1 = r1 with { Age = 2643 };
Console.WriteLine(r2_1.Age);

// Deconstruction and Positional Syntax:
var person = new PersonRecord("Oz", 0);
var (n, a) = person;  // Deconstructs automatically
Console.WriteLine($"Name: {n} | Age: {a}");

// Inheritance:

internal record PersonRecord2(string Name)
{
    public void Introduce()
    {
        Console.WriteLine($"Hi, I am {Name}");
    }
}

internal record EmployeeRecord(string Name, string Department) : PersonRecord2(Name)
{
    public void Work()
    {
        Console.WriteLine($"{Name} works in {Department}");
    }
}

internal class PersonClass
{
    public required string Name { get; set; }
    public int Age { get; set; }
}

internal record PersonRecord (string Name, int Age);


/*
 *Rule of Thumb

   Use class when the object’s identity matters (e.g., Customer, Order).

   Use record when the object’s data matters (e.g., OrderDto, GeoPoint, EventData).
 *
 */