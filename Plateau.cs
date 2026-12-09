using System;

namespace Projet
{
    public class Plateau
    {
        private char[,] plateauDeJeu;
        private List<De> ListeDe;

        public char[,] PlateauDeJeu
        {
            get { return plateauDeJeu; }
            set { plateauDeJeu = value; }
        }

        public Plateau(int x, int y)
        {
            this.plateauDeJeu = new char[x, y];
            this.ListeDe = this.CreerDesDes(reserve, new Random()); //je sais que dicoreserve existe pas mais il faut l'implementer et faire la modif ici
        }

        public void CreerDesDes(List<char> reserve, Random r)
        {
            for (int i = 0; i < 16; i++)
            {
                De cube = new De(reserve, r);
                ListeDe.Add(cube);
            }
        }


        public void RemplirPlateau(char[,] plateau)
        {
            int n = 0;
            Random r = new Random();
            for (int i = 0; i < plateau.GetLength(0); i++)
            {
                for (int j = 0; j < plateau.GetLength(1); j++)
                {
                    ListeDe[n].Lance(r);
                    this.plateauDeJeu[i, j] = ListeDe[n].FaceVisible;
                    n++;
                    if (n >= ListeDe.Count)
                        n = 0;

                }
            }
        }

        public bool Test_Plateau(string mot)
        {
            int n = 0;
            bool v = false;

            for (int i = 0; i < plateauDeJeu.GetLength(0); i++)
            {
                for (int j = 0; j < plateauDeJeu.GetLength(1); j++)
                {
                    v = false;
                    if (plateauDeJeu[i, j] == mot[n])
                    {
                        v = Test_Plateau(mot, i, j, n + 1);
                        if (v)    
                            break;
                    }
                }
            }
            return v;
        }

        public bool Test_Plateau(string mot, int x, int y, int index)
        {
            int gauche = (x == 0) ? 0 : -1;
            int droite = (x == plateauDeJeu.GetLength(0) - 1) ? 0 : 1;
            int haut = (y == 0) ? 0 : -1;
            int bas = (y == plateauDeJeu.GetLength(1) - 1) ? 0 : 1;
            bool v = false;

            if (index == mot.Length - 1)
            {
                return true; // Tous les caractères du mot ont été trouvés
            }
            for (int i = gauche; i <= droite; i++)
            {
                for (int j = haut; j <= bas; j++)
                {
                    if (i == 0 && j == 0) continue; // Ignore la case actuelle
                    if (plateauDeJeu[x + i, y + j] == mot[index + 1])
                    {
                        v = Test_Plateau(mot, x + i, y + j, index + 1); // Appel récursif pour le caractère suivant
                        if (v) return true; // Si le mot est trouvé, on peut arrêter la recherche
                    }
                }
            }
            return false; // Aucun caractère correspondant trouvé dans les cases adjacentes
        }
    }
}