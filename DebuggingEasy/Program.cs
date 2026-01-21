
/////////////////////////////////1
void Greet()
{
    Console.WriteLine("Ahoj!");
}

Greet();
Greet();
Greet();

//////////////////////////////////2
Console.Write("Zadej číslo: ");
int number = int.Parse(Console.ReadLine());
if (number > 0)
{
    Console.WriteLine("Kladné číslo");
}
else if (number < 0)
{
    Console.WriteLine("Záporné číslo");
}
else
{
    Console.WriteLine("Nula");
}
////////////////////////////////////3
int q = 1;

while (q <= 5)
{
    Console.WriteLine(q);
    q =  q + 1;
}
//////////////////////////////////////4
void PrintText(string text)
{
    Console.WriteLine(text);
}
PrintText("Programování je zábava");
//////////////////////////////////////5
for (int i = 0; i < 5; i++)
{
    Console.WriteLine("*");
}