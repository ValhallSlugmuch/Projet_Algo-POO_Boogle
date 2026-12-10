using System;
using System.Collections.Generic;

namespace Projet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Définir l'encodage de la console sur UTF-8 pour afficher correctement les caractères spéciaux

            string rejouer = "O"; // Variable pour contrôler si le joueur souhaite rejouer
            while (rejouer == "O")
            {
                try
                {
                    Jeu jeu = new Jeu(); // Créer une instance du jeu
                    jeu.Demarrer(); // Démarrer le jeu

                }
                catch(Exception ex)
                {
                    Console.WriteLine("Une erreur est survenue : " + ex.Message); // Afficher le message d'erreur en cas d'exception
                }

                Console.WriteLine("Rejouer ? (O/N)"); 
                string reponse = Console.ReadLine();
                if (reponse == null || reponse != "O")
                {
                    rejouer = "N"; 
                }
                else
                {
                    rejouer = reponse.Trim().ToUpper(); 
                }
            }
        }
    }
}