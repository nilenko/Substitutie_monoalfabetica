using System;

class Program
{
    static string alfabetClar = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    static string alfabetCriptat = "MIPODSQRTUVWXYZABCDEFGHJKL"; // permutare corecta

    static string Criptare(string text)
    {
        char[] rezultat = text.ToUpper().ToCharArray();

        for (int i = 0; i < rezultat.Length; i++)
        {
            char c = rezultat[i];

            if (c >= 'A' && c <= 'Z')
            {
                int poz = alfabetClar.IndexOf(c);
                rezultat[i] = alfabetCriptat[poz];
            }
        }

        return new string(rezultat);
    }

    static string Decriptare(string text)
    {
        char[] rezultat = text.ToCharArray();

        for (int i = 0; i < rezultat.Length; i++)
        {
            char c = rezultat[i];

            if (c >= 'A' && c <= 'Z')
            {
                int poz = alfabetCriptat.IndexOf(c);
                rezultat[i] = alfabetClar[poz];
            }
        }

        return new string(rezultat);
    }

    static void Criptanaliza(string textCriptat)
    {
        int[] frecventa = new int[26];

        for (int i = 0; i < textCriptat.Length; i++)
        {
            char c = textCriptat[i];

            if (c >= 'A' && c <= 'Z')
                frecventa[c - 'A']++;
        }

        Console.WriteLine("Frecventa literelor in textul criptat:");

        for (int i = 0; i < 26; i++)
            Console.WriteLine((char)('A' + i) + " : " + frecventa[i]);
    }

    static void Main()
    {
        Console.WriteLine("Introduceti textul:");
        string text = Console.ReadLine();
        /*
           Micul Print este povestea unui baiat venit de pe o planeta mica, care calatoreste prin Univers si intalneste diferite personaje simbolice. Prin experientele sale, el descopera importanta prieteniei, a responsabilitatii si a lucrurilor esentiale, care nu pot fi vazute cu ochii. Povestea este relatata prin intalnirea sa cu un pilot prabusit in desert
         */

        string criptat = Criptare(text);
        Console.WriteLine("\nText criptat:");
        Console.WriteLine(criptat);

        Console.WriteLine("\nText decriptat:");
        Console.WriteLine(Decriptare(criptat));

        Console.WriteLine("\nCriptanaliza:");
        Criptanaliza(criptat);
    }
}

