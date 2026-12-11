using System;
using System.Collections.Generic;

namespace Projet
{
    public class Joueur
    {
        private string nom;
        private int score;
        private Dictionary<string, int> motsTrouves; // Dictionnaire pour stocker les mots trouvés et le nombre de fois qu'ils ont été trouvés

        public Joueur(string nom)
        {
            if (nom == null || nom.Trim() == "")
            {
                throw new ArgumentException("Le nom du joueur ne peut pas être vide.");
            }
            this.nom = nom;
            this.score = 0;
            this.motsTrouves = new Dictionary<string, int>();
        }

        public string Nom
        {
            get { return this.nom; }
        }

        public int Score
        {
            get { return this.score; }
        }

        public Dictionary<string, int> MotsTrouves
        {
            get { return this.motsTrouves; }
        }

        public bool Contain(string mot) /// Vérifie si le mot a déjà été trouvé par le joueur
        {
            if (mot == null || mot.Trim() == "")
            {
                return false;
            }
            return this.motsTrouves.ContainsKey(mot.Trim().ToUpper()); 
        }

        public void Add_Mot(string mot) /// Ajoute un mot trouvé par le joueur à la liste des mots trouvés
        {
            if (mot == null || mot.Trim() == "")
            {
                return;
            }

            string motMajuscule = mot.Trim().ToUpper();

            if (this.motsTrouves.ContainsKey(motMajuscule))
            {
                this.motsTrouves[motMajuscule]++;
            }
            else
            {
                this.motsTrouves.Add(motMajuscule, 1);
            }
            
        }

        public void Add_Score(int valeur) /// Ajoute la valeur au score du joueur
        {
            this.score += valeur;
        }

        public string toString() /// Retourne une chaîne de caractères qui décrit le joueur, son score et les mots trouvés
        {
            string description = "Joueur : " + this.nom + "\nScore : " + this.score + "\nMots trouvés :\n";
            if (this.motsTrouves.Count == 0)
            {
                description += "Aucun mot trouvé.\n";
            }
            else
            {
                foreach (KeyValuePair<string, int> element in this.motsTrouves) /// Affiche les mots trouvés et le nombre de fois qu'ils ont été trouvés
                {
                    description += element.Key + " : " + element.Value + " fois\n";
                }
            }
            return description;
        }
    }
   
    

  
  
}