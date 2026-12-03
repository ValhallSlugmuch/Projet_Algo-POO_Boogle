using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

public class De
{
    private char valeur;
    private Random random;

    public char Valeur
    {
        get { return valeur; }
        set { valeur = value; }
    }

    public De()
    {
        random = new Random();
    }

    public char Lancer(string lettres)
    {
        if (string.IsNullOrEmpty(lettres))
        {
            Console.WriteLine("La chaîne de lettres ne peut pas être vide.");
            return '\0';
        }

        int index = random.Next(lettres.Length);
        valeur = lettres[index];
        return valeur;
    }
    public override string ToString()
    {
        return $"Valeur du dé: {valeur}";
    }
}
