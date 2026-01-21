/*
{
    string s = Console.ReadLine();

    if (s == "konec")
    {
        break;
    }
} while (true)

Console.WriteLine("program skoncil");

/*
for (int i = 0; i < 10; i++)
{
    Console.WriteLine(i + i);
}
*/

/*
int target = 10;

int sum = 0;

for (int i = 0; i <= target; i++)
{
    sum += i;
}

Console.WriteLine($"Suma cisel od 0 - {target}: {sum}");
*/

/*
 ////////////////////// sude liche cislo!!! //////////////////////////////////////
int start = 0;
int end = 10;

for (int i = start; i <= end; i++)
{
    start += i;
    if (i % 2 == 0)
    {
        Console.WriteLine(i + " sude");
     
    }
    else
    {
     Console.WriteLine(i + " liche");
     
    }
}
*/

//////////////////////////////// generator nahodnych cisel ///////////////////////////////////
/*
Random random = new Random();
int target = random.Next(1, 11);


for (int i = 0; i < 3; i++)
{ 
    string uhod = Console.ReadLine();
    int uhodint = int.Parse(uhod);
    
    
    if (uhodint == target)
    {
        Console.WriteLine("Spravne");
        break;
    }
    else
    {
        Console.WriteLine("Spatne");
    }
}
*/

////////////////////////// stromecek /////////////////////////////
/*
int size = 4;
for (int i = 1; i <= size; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write(j + " ");
    }
    Console.WriteLine();
}
*/

///////////////// cyklus s menum //////////////////////
while (true)
{
    
    Console.WriteLine("Vyber si moznost: ");
    Console.WriteLine("1 ahoj 1");
    Console.WriteLine("2 cau 2");
    Console.WriteLine("3 cus 3");
    Console.WriteLine("9 nazdar 9");
    string moznost = Console.ReadLine();

    int moznostint = int.Parse(moznost);

    if (moznostint == 1)
    {
        Console.WriteLine("ahoj");
    }
    else if (moznostint == 2)
    {
        Console.WriteLine("cau");
    }
    else if (moznostint == 3)
    {
        Console.WriteLine("cus");
    }
    else if (moznostint == 9)
    {
        Console.WriteLine("nazdar");
        break;
    }
    else
    {
        Console.WriteLine("Vyber si z mozností");
    }
}