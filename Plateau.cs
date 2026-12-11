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

            for (int i = 0; i < this.taille; i++)
            {
                bool[,] utilise = new bool[this.taille, this.taille]; // Tableau pour marquer les cases déjà utilisées
                for (int j = 0; j < this.taille; j++)
                {
                    if (Chercher(mot, 0, i, j, utilise))
                    {
                        return true;
                    }
                }
            }
            return false; // Le mot n'a pas été trouvé sur le plateau

        }

        private bool Chercher(string mot, int index, int ligne, int colonne, bool[,] utilise)
        {
            if (ligne < 0 || ligne >= this.taille || colonne < 0 || colonne >= this.taille)
            {
                return false; // Hors des limites du plateau
            }

            if (utilise[ligne, colonne] || this.des[ligne, colonne].FaceVisible != mot[index])
            {
                return false; // La case a déjà été utilisée ou la lettre ne correspond pas
            }

            if (index == mot.Length - 1)
            {
                return true; // Le mot a été trouvé
            }

            utilise[ligne, colonne] = true; // Marquer la case comme utilisée

            // On explore les cases adjacentes (8 directions)
            for (int dl = -1; dl <= 1; dl++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    if (dl != 0 || dc != 0) // Ne pas rester sur la même case
                    {
                        if (Chercher(mot, index + 1, ligne + dl, colonne + dc, utilise))
                        {
                            return true; // Le mot a été trouvé dans une direction adjacente
                        }
                    }
                }
            }

            utilise[ligne, colonne] = false; // La case n'est plus utilisée pour d'autres chemins
            return false; // Le mot n'a pas été trouvé à partir de cette position
        }

        private List<char> ChargerReserve(string cheminLettres)
        {
            if (!File.Exists(cheminLettres))
            {
                throw new FileNotFoundException($"Le fichier n'a pas été trouvé.");
            }

            List<char> reserve = new List<char>();
            string[] lignes = File.ReadAllLines(cheminLettres);
            for (int i = 0; i < lignes.Length; i++)
            {
                if (lignes[i].Trim().Length == 0)
                {
                    continue; // Ignorer les lignes vides
                }

                string[] morceaux = lignes[i].Split(",");
                char lettre = char.ToUpper(morceaux[0].Trim()[0]); // Prendre la première lettre de chaque ligne
                int nombre = int.Parse(morceaux[1].Trim()); // Prendre le nombre associé à la lettre
                for (int k = 0; k < nombre; k++)
                {
                    reserve.Add(lettre); // Ajouter la lettre à la réserve le nombre de fois spécifié
                }
            }
            return reserve;
        }
        
            
        

        

            
        
    }
}