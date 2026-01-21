

Console.Write("Enter age: ");
string agestring = Console.ReadLine();
int age = int.Parse(agestring);

if (age > 150 || age < 0)
{
    Console.WriteLine("ses mrtvy brasko");
}
else if (age < 18)
{
    Console.WriteLine("nezletili");
}
else if  (age > 65)
{
    Console.WriteLine("senior");
}
else
{
    Console.WriteLine("dospeli");
}