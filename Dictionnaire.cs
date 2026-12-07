using System;
using System.IO;

namespace Projet
{
    
    /// Classe qui importe un dictionnaire de mots à partir d'un fichier texte et permet de rechercher des mots dans ce dictionnaire.
    /// Les dictionnaires sont triés par ordre alphabétique
    
    public class Dictionnaire
    {
        /// Tableau des mots du dictionnaire
        private string[] mots;

        /// Langue du dictionnaire (Français ou Anglais)
        private string langue;

        /// Constructeur qui charge les mots du fichier puis les trie.
        
        public Dictionnaire(string cheminFichier, string langue)
        {
            if (!File.Exists(cheminFichier))
            {
                throw new FileNotFoundException("Le fichier de mots est introuvable : " + cheminFichier);
            }

            this.langue = langue;

            // Lecture du fichier puis découpe des mots
            string contenu = File.ReadAllText(cheminFichier);
            char[] separateurs = { ' ', '\r', '\n', '\t' }; /// Les séparateurs sont les espaces, les retours à la ligne et les tabulations
            this.mots = contenu.Split(separateurs, StringSplitOptions.RemoveEmptyEntries); /// On supprime les entrées vides pour éviter les mots vides dans le dictionnaire

            // Tous les mots sont mis en majuscules pour que les comparaisons soient cohérentes
            for (int i = 0; i < this.mots.Length; i++)
            {
                this.mots[i] = this.mots[i].Trim().ToUpper(); 
            }

            Tri_QuickSort();
        }

        /// Langue du dictionnaire.
        public string Langue
        {
            get { return this.langue; }
        }

        /// Nombre de mots dans le dictionnaire.
        public int NbMots
        {
            get { return this.mots.Length; }
        }

        /// Retourne une chaîne de caractères qui décrit le dictionnaire 
        
        public string toString()
        {
            string description = "Dictionnaire en " + this.langue + " : " + this.mots.Length + " mots\n";

            // 1. Nombre de mots par longueur
            int longueurMax = 0;
            for (int i = 0; i < this.mots.Length; i++)
            {
                if (this.mots[i].Length > longueurMax)
                {
                    longueurMax = this.mots[i].Length;
                }
            }

            int[] nbParLongueur = new int[longueurMax + 1];
            for (int i = 0; i < this.mots.Length; i++)
            {
                nbParLongueur[this.mots[i].Length]++;
            }

            description += "\nNombre de mots par longueur :\n";
            for (int l = 1; l <= longueurMax; l++)
            {
                if (nbParLongueur[l] > 0)
                {
                    description += l + " lettres : " + nbParLongueur[l] + " mots\n";
                }
            }

            // 2. Nombre de mots par première lettre
            int[] nbParLettre = new int[26];
            for (int i = 0; i < this.mots.Length; i++)
            {
                int position = this.mots[i][0] - 'A';
                if (position >= 0 && position < 26)
                {
                    nbParLettre[position]++;
                }
            }

            description += "\nNombre de mots par lettre :\n";
            for (int k = 0; k < 26; k++)
            {
                char lettre = (char)('A' + k);
                description += lettre + " : " + nbParLettre[k] + " mots\n";
            }

            return description;
        }

        /// Teste si un mot appartient au dictionnaire (recherche dichotomique récursive).
        /// mot : le mot à chercher.
        /// Retourne : true si le mot est dans le dictionnaire, false sinon.
        public bool RechDichoRecursif(string mot)
        {
            if (mot == null || mot.Length == 0)
            {
                return false;
            }
            return RechDichoRecursif(mot.Trim().ToUpper(), 0, this.mots.Length - 1);
        }

        /// Recherche dichotomique récursive entre les indices debut et fin du tableau trié.
        /// À chaque appel, on compare le mot avec celui du milieu et on ne garde que la moitié utile.
        /// mot : le mot à chercher (en majuscules).
        /// debut : premier indice de la zone de recherche.
        /// fin : dernier indice de la zone de recherche.
        /// Retourne : true si le mot est trouvé, false sinon.
        private bool RechDichoRecursif(string mot, int debut, int fin)
        {
            // Cas d'arrêt : la zone de recherche est vide
            if (debut > fin)
            {
                return false;
            }

            int milieu = (debut + fin) / 2;
            int comparaison = string.CompareOrdinal(this.mots[milieu], mot);

            if (comparaison == 0)
            {
                return true;                                           // mot trouvé
            }
            else if (comparaison < 0)
            {
                return RechDichoRecursif(mot, milieu + 1, fin);        // chercher dans la moitié droite
            }
            else
            {
                return RechDichoRecursif(mot, debut, milieu - 1);      // chercher dans la moitié gauche
            }
        }

        /// Trie le tableau de mots par ordre alphabétique avec le tri rapide (QuickSort).
        public void Tri_QuickSort()
        {
            if (this.mots.Length > 1)
            {
                QuickSort(0, this.mots.Length - 1);
            }
        }

        /// Tri rapide récursif de la zone du tableau comprise entre debut et fin.
        /// On choisit le mot du milieu comme pivot, on place à gauche les mots plus petits
        /// et à droite les mots plus grands, puis on trie chaque partie de la même façon.
        /// debut : premier indice de la zone à trier.
        /// fin : dernier indice de la zone à trier.
        private void QuickSort(int debut, int fin)
        {
            string pivot = this.mots[(debut + fin) / 2];
            int i = debut;
            int j = fin;

            while (i <= j)
            {
                // On avance i tant que le mot est plus petit que le pivot
                while (string.CompareOrdinal(this.mots[i], pivot) < 0)
                {
                    i++;
                }
                // On recule j tant que le mot est plus grand que le pivot
                while (string.CompareOrdinal(this.mots[j], pivot) > 0)
                {
                    j--;
                }
                // On échange les deux mots mal placés
                if (i <= j)
                {
                    string temp = this.mots[i];
                    this.mots[i] = this.mots[j];
                    this.mots[j] = temp;
                    i++;
                    j--;
                }
            }

            // Appels récursifs sur les deux parties
            if (debut < j)
            {
                QuickSort(debut, j);
            }
            if (i < fin)
            {
                QuickSort(i, fin);
            }
        }
    }
}