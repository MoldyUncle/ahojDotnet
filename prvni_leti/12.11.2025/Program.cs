
/*
string veta = "  Dnes je hezky.  ";

//Velikost pisma
Console.WriteLine(veta.ToUpper());
Console.WriteLine(veta.ToLower());

//Odstranit mezer
Console.WriteLine(veta);
Console.WriteLine(veta.Trim());

//Hledat
Console.WriteLine(veta.Contains("Dnes")); //true nebo false
Console.WriteLine(veta.IndexOf(" ")); //pozice 1. výskytu

//začátek/konec
Console.WriteLine(veta.StartsWith("Dnes"));
Console.WriteLine(veta.EndsWith("hezky."));
*/


/*
int pocet = 0;

Console.WriteLine("Napiš jmeno");
string vstup = Console.ReadLine();

Console.WriteLine(vstup.Trim());
Console.WriteLine(vstup.Length);
Console.WriteLine(vstup.ToUpper());
Console.WriteLine(vstup.ToUpper().Contains("JAN"));
Console.WriteLine(vstup[0]);
Console.WriteLine(vstup[(vstup.Length - 1)]);
*/

/*
string datum = "2025-11-12T16:00";
string rok = datum.Substring(0,4);
string cas = datum.Substring(11);
string den = datum.Substring(5,5);

Console.WriteLine($"Rok: {rok}, Cas: {cas}, Den: {den}");


string text = "Cena: 100 Kc; Doprava: 50 Kc";
string opraveno = text.Replace("Kc", "CZK");
Console.WriteLine($"Opraveno: {opraveno}");

string csvRadek = "Pavel;Novak;38;Praha";
string[] casti = csvRadek.Split(";");
Console.WriteLine($"Jméno: {casti[0]}, Příjmení: {casti[1]}, Věk:  {casti[2]}, Město:  {casti[3]}");
*/

//////////////////////////////////////// UKOL 1 /////////////////////////////////////////////////
/*
Console.WriteLine("Napis jmeno a prijmeni");
string vstup = Console.ReadLine();
string trimvstup = vstup.Trim();
trimvstup = trimvstup.ToLower();
Console.WriteLine(trimvstup.IndexOf(" "));
string[] casti = trimvstup.Split(" ");
string jmeno = casti[0].Substring(0,1).ToUpper();
string zacatek = casti[1].ToUpper();
string konec = casti[1].ToLower();
string konecni = konec.Substring(1);
Console.WriteLine(jmeno + ". " +zacatek[0] + konecni);
*/
//////////////////////////////////////// UKOL 2 /////////////////////////////////////////////////
/*
string data = "JMENO=Karel;VEK=45;MESTO=Praha";
string[] oprava = data.Split(";");
string jm = oprava[0].Split("JMENO=")[1];
string vek = oprava[1].Split("VEK=")[1];
string mesto = oprava[2].Split("MESTO=")[1];
Console.WriteLine($"{jm} {vek} {mesto}");
*/



//první způsob
string[] radky = File.ReadAllLines("data.txt");

foreach (var ahoj in radky)
{
    Console.WriteLine(ahoj);
}

//druhy způsob
if (File.Exists("data.txt"))
{
    StreamReader sr  = new StreamReader("data.txt");
    string line = sr.ReadLine();
    
    Console.WriteLine(line);

    while (line != null)
    {
        Console.WriteLine(line);
        line = sr.ReadLine();
    }
    
    sr.Close(); //zavírat soubor
    
    StreamWriter sw = new StreamWriter("data.txt");
    sw.WriteLine("\nDobrý");
    sw.WriteLine("Den");

    for (int i = 0; i < 10; i++)
    {
        sw.WriteLine(i);
    }
    sw.Close();
}