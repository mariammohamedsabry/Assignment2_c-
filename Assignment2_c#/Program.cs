Task1();
Task2();
Task3();
Task4();
Task5();
Task6();
Task7();

static void Task1()
{
    Console.WriteLine("--- Task 1 ---");
    Console.Write("Enter a number: ");
    int number = int.Parse(Console.ReadLine()!);
    Console.WriteLine("You entered: " + number);
}

static void Task2()
{
    Console.WriteLine("--- Task 2 ---");
    string text = "123abc";
    try
    {
        int result = Convert.ToInt32(text);
        Console.WriteLine(result);
    }
    catch (FormatException ex)
    {
        Console.WriteLine("Error: " + ex.Message);
    }
    // What happens: FormatException is thrown because the string is not a valid number.
}

static void Task3()
{
    Console.WriteLine("--- Task 3 ---");
    double a = 0.1;
    double b = 0.2;
    double sum = a + b;
    Console.WriteLine(sum);          // 0.30000000000000004
    Console.WriteLine(sum == 0.3);   // False
    // What happens: floating-point numbers are stored approximately,
    // so the result is not exactly 0.3.
}

static void Task4()
{
    Console.WriteLine("--- Task 4 ---");
    string str = "Hello World";
    string sub = str.Substring(6, 5);
    Console.WriteLine(sub);   // World
}

static void Task5()
{
    Console.WriteLine("--- Task 5 ---");
    int x = 10;
    int y = x;
    y = 20;
    Console.WriteLine("x = " + x);   // 10
    Console.WriteLine("y = " + y);   // 20
    // What happens: value types are copied, so changing y does not affect x.
}

static void Task6()
{
    Console.WriteLine("--- Task 6 ---");
    Person p1 = new Person { Name = "Ahmed" };
    Person p2 = p1;
    p2.Name = "Mohamed";
    Console.WriteLine(p1.Name);   // Mohamed
    Console.WriteLine(p2.Name);   // Mohamed
    // What happens: both variables reference the same object,
    // so the change appears in both.
}

static void Task7()
{
    Console.WriteLine("--- Task 7 ---");
    string first = "Hello";
    string second = "World";
    string combined = first + " " + second;
    Console.WriteLine(combined);  //Hello World
}

class Person
{
    public string Name = "";
}

/*
Multiple choice answers:
Q8:  b) A value 1 will be assigned to d
Q9:  d) 6 1
Q10: d) 7 7
*/
