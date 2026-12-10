using System;
using System.Collections.Generic;

namespace Projet
{
    
    ///  Classe qui réprésente le plateau du jeu. Un tableau carré de dés.
    /// La lettre visible de chaque dé forme la grille sur laquelle les joueurs peuvent former des mots.
    
    public class Plateau
    {
        private De[,] des; // Tableau de dés représentant le plateau
        private int taille; // Taille du plateau (4x4 par défaut)

        /// Constructeur : crée un plateau de taille n x n à partir des lettres de Lettres.txt.
        public Plateau(int taille, string cheminLettres, Random r)
        {
            if (taille < 1)
            {
                throw new ArgumentException("La taille du plateau doit être supérieure ou égale à 1.");
            }
            this.taille = taille;
            this.des = new De[taille, taille];

            List<char> reserve = ChargerReserve(cheminLettres); // Charger la réserve de lettres à partir du fichier Lettres.txt

            for (int i = 0; i < taille; i++)
            {
                for (int j = 0; j < taille; j++)
                {
                    this.des[i, j] = new De(reserve, r); // Créer un dé pour chaque case du plateau
                }
            }

        }

        public void Afficher()
        {
            for (int i = 0; i < taille; i++)
            {
                for (int j = 0; j < taille; j++)
                {
                    Console.Write(this.des[i, j].FaceVisible + " "); // Afficher la lettre visible du dé à la position (i, j)
                }
                Console.WriteLine(); // Nouvelle ligne après chaque rangée
            }
        }

        public int Taille
        {
            get { return this.taille; }
        }

        public void Lancer(Random r)
        {
            for (int i = 0; i < taille; i++)
            {
                for (int j = 0; j < taille; j++)
                {
                    this.des[i, j].Lance(r); // Lancer chaque dé pour obtenir une nouvelle face visible
                }
            }
        }

        public char Lettre(int i, int j)
        {
            return this.des[i, j].FaceVisible; // Retourne la lettre visible du dé à la position (i, j)
        }

        public string toString()
        {
            string description = "";
            for (int i = 0; i < taille; i++)
            {
                for (int j = 0; j < taille; j++)
                {
                    description += this.des[i, j].FaceVisible + " "; // Ajouter la lettre visible du dé à la description
                }
                description += "\n"; // Nouvelle ligne après chaque rangée
            }
            return description;
        }

        public bool Test_Plateau(string mot, Dictionnaire dictionnaire) /// Teste si le mot est valide sur le plateau dans la langue du dictionnaire
        {
            if (mot == null || mot.Trim().Length < 2)
            {
                return false;
            }

            mot = mot.Trim().ToUpper();

            if (!dictionnaire.RechDichoRecursif(mot))
            {
                return false; // Le mot n'est pas dans le dictionnaire
            }


            /// En cours de dev
           // frere met des descrpitions dans tes commits s'il te plait sinon je sais pas ce que tu fais
        }
        
            
        

        

            
        
    }
}