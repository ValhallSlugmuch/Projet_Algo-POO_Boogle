using System;
using System.Collections.Generic;

namespace Projet
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Plateau plateau = new Plateau(4, "Lettres_FR.txt", new Random());
            Console.WriteLine(plateau.toString());
        }
    }
}