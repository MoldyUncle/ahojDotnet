
/*
for (int i = 0; i <= 100; i++)
{
    float celsius1 = i - 32;
    float celsius2 = celsius1 * 5 / 9;
    Console.WriteLine(i + " F = " + celsius2 + " Celsia");
}
*/

/*
for (int i = 1; i <= 100; i++)
{
    bool jePrvocislo = true;
    Console.Write(i + ": ");
    for (int j = 2; j < i; j++)
    {
        if (i % j == 0)
        {
         Console.Write(j + " ");
         jePrvocislo = false;
        }
    }

    if (jePrvocislo)
    {
        Console.Write("prvocislo");
    }
    Console.WriteLine();
}
*/

while (true)
{
    int vysledek = 1;
    Console.WriteLine("Math menu");
    Console.WriteLine("1. Faktorial");
    Console.WriteLine("2. Mocniny");
    Console.WriteLine("3. Konec");
    Console.WriteLine("Vyber 1-3: ");
    Console.WriteLine();
    String moznost = Console.ReadLine();
    int moznpstint = int.Parse(moznost);

    if (moznpstint == 1)
    {
        Console.WriteLine("Napiš číslo: ");
        string faktorial = Console.ReadLine();
        int faktorialint = int.Parse(faktorial);
        for (int i = 1; i <= faktorialint; i++)
        {
            vysledek = vysledek * i;
        } 
        Console.WriteLine(vysledek);
    }
    else if (moznpstint == 2)
    {
        Console.WriteLine("Napiš mocněnec: ");
        string mocnenec = Console.ReadLine();
        int mocnenecint = int.Parse(mocnenec);
        Console.WriteLine("Napiš exponent");
        string exponent = Console.ReadLine();
        int exponentint = int.Parse(exponent);
        for (int i = 1; i <= exponentint; i++)
        {
            vysledek = i * (mocnenecint * mocnenecint); ;
        }
        Console.WriteLine(vysledek);
    }
    else if (moznpstint == 3)
    {
        Console.WriteLine("KONEC");
        break;
    }
    else
    {
        Console.WriteLine("Napiš číslo znova a líp");
    }

}