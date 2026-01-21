
/*
Console.WriteLine("Napiš Heselo");
string heselo = Console.ReadLine();

if (heselo.Length > 8 || !heselo.Contains("password"))
{
        Console.WriteLine("Heslo dobré");
}
else
Console.WriteLine("Heslo spatne");
*/


bool JeHeslo(string heselo)
{
    return heselo.Length > 8 && !heselo.Contains("password");
}

Console.WriteLine("napis heslo");
string input =  Console.ReadLine();

if (JeHeslo(input))
{
    Console.WriteLine("dobre");
}
else
{
    Console.WriteLine("mega spatne");
}