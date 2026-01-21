
double ConvertToEuro(double czk)
{
    double euro = czk / 24.14;
    return euro;
}

string input = Console.ReadLine();
double czk = double.Parse(input);

double euro = ConvertToEuro(czk);
Console.WriteLine("Hodnota v EUR: " + euro);