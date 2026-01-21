/* kg / m * m
váha kg
výška cm
*/

Console.Clear();


Console.WriteLine("váha kg: ");
string vaha = Console.ReadLine();
Console.WriteLine("výška cm: ");
string vyska = Console.ReadLine();

float vahafloat = float.Parse(vaha);
float vyskafloat = float.Parse(vyska);

float vyskaMfloat = float.Parse(vyska) / 100;

float vysledek = vahafloat / (vyskafloat * vyskafloat);

Console.WriteLine(vysledek);

if (vysledek >= 30)
{
    Console.WriteLine("obezita");
}
else if (vysledek >= 25)
{
    Console.WriteLine("normal");
}