
////////////////////////////////1
int Bigger(int a, int b)
{
    if (a > b)
    {
        return a;
    }
    else
    {
        return b;
    }
}

int vetsi = Bigger(3, 2);
Console.WriteLine("vetsi je::: " + vetsi);
/////////////////////////////////2
bool IsEven(int number)
{
    if (number % 2 == 0)
    {
        return true;
    }
    else
    {
        return false;
    }
}
Console.Write("Zadej číslo: ");
int n = int.Parse(Console.ReadLine());
if (IsEven(n))
{
    Console.WriteLine("Sudé");
}
else
{
    Console.WriteLine("Liché");
}
///////////////////////////3

void Countdown(int n)
{
   for (int i = n; i > 0; i = i-1)
   {
       Console.WriteLine(i);
   }
}

Countdown(5);

///////////////////////////4
int SumFromOne(int n)
{
    int sum = 0;
    for (int i = 0; i <= n; i++)
    {
        sum += i;
    }
    return sum;
}

Console.WriteLine(SumFromOne(10));
////////////////////////////////5
while (true)
{
    Console.WriteLine("pozdrav::::");
    Console.WriteLine("soucet:::::");
    Console.WriteLine("honec::::::");
    
    string volba = Console.ReadLine();
    
    if (volba == "p" || volba == "pozdrav")
    {
        Console.WriteLine("ahoj  :-)");
    }
    
    else if (volba == "s" || volba == "soucet")
    {
        Console.WriteLine("napis prvni cislo::::");
        string cislo1string = Console.ReadLine();
        Console.WriteLine("napis znamenko:::::::");
        string znamenko = Console.ReadLine();
        Console.WriteLine("napis druhe cislo::::");
        string cislo2string = Console.ReadLine();
        
        int cislo1 = int.Parse(cislo1string);
        int cislo2 = int.Parse(cislo2string);

        if (znamenko == "+")
        {
            int vysledek = cislo1 + cislo2;
            Console.WriteLine("vysledek je:::" + vysledek);
        }
        else if (znamenko == "-")
        {
            int vysledek = cislo1 - cislo2;
            Console.WriteLine("vysledek je:::" + vysledek);
        }
        else if (znamenko == "*")
        {
            int vysledek = cislo1 * cislo2;
            Console.WriteLine("vysledek je:::" + vysledek);
        }
        else if (znamenko == "/")
        {
            int vysledek = cislo1 / cislo2;
            Console.WriteLine("vysledek je:::" + vysledek);
        }
        else
        {
            Console.WriteLine("nekde je chybka :-(");
        }
    }
    
    else if (volba == "k" || volba == "konec")
    {
        Console.WriteLine("!!KONEC!!");
        break;
    }
}