/*
// Deklarace pole
int[] mojeCisla;

// Inicializace
mojeCisla = new int[5];

// Kombinace
int[] znamky = new int[5];

// Přístup k prvkům
znamky[0] = 1; // Prvni pozice
znamky[1] = 3;
znamky[4] = 2; // Posledni pozice

int prvniZnamka = znamky[0];
Console.WriteLine(prvniZnamka);

Console.WriteLine(znamky[3]);

string[] dnyTydnu = new string[7];

dnyTydnu[0] = "Pondélí";

string[] dnyTydnu2 = {"Pondělí", "Úterý", "Středa", "Čtvrtek", "Pátek"};

Console.WriteLine(dnyTydnu2[1] + ", " +  dnyTydnu2[2]);

int velikost = dnyTydnu2.Length;

Console.WriteLine("Velikost pole Dny Tydnu: " +  velikost);

for (int i = 0; i < dnyTydnu2.Length; i++)
{
    Console.WriteLine(dnyTydnu2[i]);
}
*/

///////////////////////////////// UKOL 1 /////////////////////////

string[] nakupniSeznam = new string[3];

string[] nakupniSeznam2 = {"maso", "vajco", "salat", "lzicka"};

Console.WriteLine(nakupniSeznam2[0] + ", " + nakupniSeznam2[3]);

Console.WriteLine("Seznam má celkem: " +  nakupniSeznam.Length);

///////////////////////////////// UKOL 2 /////////////////////////

int[] cisla = {1, 2, 3, 4, 5, 6};

int soucet = cisla[0] +  cisla[1];

cisla[2] = 99;

Console.WriteLine(soucet);
Console.WriteLine(cisla[2]);