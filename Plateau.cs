using System;

namespace Projet
{
    public class Plateau
{
    private char[,] plateauDeJeu;
    private List<De> ListeDe;
    
    public char[,] PlateauDeJeu { 
        get { return plateauDeJeu; } 
        set { plateauDeJeu = value; } 
    }

    public Plateau(int x, int y)
    {
        this.plateauDeJeu = new char[x, y];
        this.ListeDe = this.CreerDesDes(Dico.reserve, new Random()); //je sais que dicoreserve existe pas mais il faut l'implementer et faire la modif ici
    }

    public void CreerDesDes(List<char> reserve, Random r)
    {
        for (int i = 0; i < plateauDeJeu.GetLength(0) * plateauDeJeu.GetLength(1); i++)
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
                this.plateauDeJeu[i, j] = ListeDe[n].FaceVisible();
                n++;
            }
        }
    }
}}