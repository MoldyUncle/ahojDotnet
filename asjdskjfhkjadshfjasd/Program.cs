
/*
int[] cisla = new int[5];
for (int i = 0; i < cisla.Length; i++)
{
    Boolean platnyVstup = false;
    while (platnyVstup == false)
    {
        Console.WriteLine("Zadej " + (i+1) + ". číslo");
        string vstup = Console.ReadLine();
        int hodnota = int.Parse(vstup);

        if (hodnota <= 5 && hodnota >= 1)
        {
            platnyVstup = true;
            cisla[i] = hodnota;
        }
        else
        {
            Console.WriteLine("Špatné číslo");
        }
    }
}

int soucet = 0;
int minimum = cisla[0];
int maximum = cisla[0];
int pocetPetek = 0;
int pocetJednicek = 0;

for (int i = 0; i < cisla.Length; i++)
{
    soucet =  soucet + cisla[i];
    if (cisla[i] < minimum)
    {
        minimum = cisla[i];
    }

    if (cisla[i] > maximum)
    {
        maximum = cisla[i];
    }

    if (cisla[i] == 5)
    {
        pocetPetek++;
    }

    if (cisla[i] == 1)
    {
        pocetJednicek++;
    }
}
double prumer = (double)soucet / cisla.Length;
Console.WriteLine("Prumer je: " +  prumer);
Console.WriteLine("Soucet je: " + soucet);
Console.WriteLine("Minumum je: " + minimum);
Console.WriteLine("Maximum je: " + maximum);

for (int znamka = 1; znamka <= 5; znamka++)
{
    int pocet = 0;

    for (int j = 0; j < cisla.Length; j++)
    {
        if (cisla[j] == znamka)
        {
            pocet++;
        }
    }
    
    Console.WriteLine("Pocet " + znamka + " je: " + pocet);
}

for (int i = 0; i < cisla.Length; i++)
{
    string slovne = "";
    switch (cisla[i])
    {
        case 1:
            slovne = "Vyborně";
            break;
        case 2:
            slovne = "Chvalím";
            break;
        case 3:
            slovne = "Dobré";
            break;
        case 4:
            slovne = "Dostatek";
            break;
        case 5:
            slovne = "Nedostatek";
            break;
        default:
            slovne = "X";
            break;
    }
    Console.WriteLine("Znamka " + cisla[i] + " na " + i + ". pozici:" + slovne);
}
*/

///////////////////////////// Ukol 1 ///////////////////////////
int[] cislo =  new int[10];
for (int i = 0; i < cislo.Length; i++)
{
    Console.WriteLine("Napiš " + (i+1) + ". číslo");
    string vstup = Console.ReadLine();
    int vstupint = int.Parse(vstup);
    cislo[i] = vstupint;
}

for (int i = 0; i < cislo.Length; i++)
{
    Console.WriteLine(cislo[i]);
}

int[] cislo2 = new int[10];
for (int i = cislo.Length; i > 0; i--)
{
    Console.WriteLine(cislo[i]);
}

///////////////////////////// Ukol 2 ///////////////////////////

/*
string[] jmeno = {"A", "B", "C", "D", "E"};
Console.WriteLine("Napis jmeno A-E: ");
string vstupjmeno = Console.ReadLine();
*/