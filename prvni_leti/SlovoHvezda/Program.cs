
void Frameword(string word)
{
    for (int i = 0; i < word.Length + 4; i++)
    {
        Console.Write("+");
    }
    Console.WriteLine();
    Console.WriteLine("+ " + word + " +");
    for (int i = 0; i < word.Length + 4; i++)
    {
        Console.Write("+");
    }
}

Frameword("Programování");