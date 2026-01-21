

void Greet(string name)
{
    Console.WriteLine("ahoj" + " " + name);
}

int AddTwoNumbers(int a, int b)
{
    return a + b;
}

int MakeDouble(int x)
{
    return x * 2;
}
    
    
Greet("Matej");

int x = AddTwoNumbers(3, 4);
Console.WriteLine(x);

x = MakeDouble(x);
Console.WriteLine(x);


