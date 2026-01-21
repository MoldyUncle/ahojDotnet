
int setA = 0;
int setB = 0;

int gemA = 0;
int gemB = 0;

string bodA = "0";
string bodB = "0";

while (true)
{
    Console.WriteLine("SETY: " + setA + "-" + setB);
    Console.WriteLine("GEMY: " + gemA + "-" + gemB);
    Console.WriteLine("BODY: " + bodA + "-" + bodB);
    Console.WriteLine("Napiš kdo má dostat BOD: ");
    string vstup = Console.ReadLine();
    Console.Clear();

    if (vstup != "a" && vstup != "b")
    {
        Console.WriteLine("Napiš správný pin dík  :-)");
    }
    
///////////////////////////////// TÝM A ////////////////////////////////  
    if (vstup == "a")
    {
        if (bodA == "0")
        {
            bodA = "15";
        }
        else if (bodA == "15")
        {
            bodA = "30";
        }
        else if (bodA == "30")
        {
            bodA = "40";
        }
        else if (bodA == "40")
        {
            bodA = "41";
        }
    }
    
    if (bodA == "41")
    {
        bodB = "0";
        bodA = "0";
        gemA++;
    }

    if (gemA == 6)
    {
        gemA = 0;
        setA++;
    }

    if (setA == 2)
    {
        Console.WriteLine("Tým A vyhrál hru");
        break;
    }
    
///////////////////////////////// TÝM B ////////////////////////////////    
    if (vstup == "b")
    {
        if (bodB == "0")
        {
            bodB = "15";
        }
        else if (bodB == "15")
        {
            bodB = "30";
        }
        else if (bodB == "30")
        {
            bodB = "40";
        }
        else if (bodB == "40")
        {
            bodB = "41";
        }
    }

    if (bodB == "41")
    {
        bodA = "0";
        bodB = "0";
        gemB++;
    }
    
    if (gemB == 6)
    {
        gemB = 0;
        setB++;
    }

    if (setB == 2)
    {
        Console.WriteLine("Tým B vyhrál hru");
        break;
    }

}