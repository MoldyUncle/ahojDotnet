
Console.Write("napis prvni cislo: ");
string cislo1 = Console.ReadLine();

Console.Write("napis druhe cislo: ");
string cislo2 = Console.ReadLine();

Console.Write("napis znamenko cislo: ");
string znamenko = Console.ReadLine();

int cislo1int = int.Parse(cislo1);
int cislo2int = int.Parse(cislo2);

if (znamenko == "+")
{
    Console.WriteLine(cislo1int + cislo2int);
}
else if (znamenko == "-")
{
    Console.WriteLine(cislo1int - cislo2int);
}
else if (znamenko == "*")
{
    Console.WriteLine(cislo1int * cislo2int);
}
else if (znamenko == "/")
{
    Console.WriteLine(cislo1int / cislo2int);
}
else
{
    Console.WriteLine("nezname znamenko");
}
