public class Plateau
{
    private char[,] plateauDeJeu;
    
    public char[,] PlateauDeJeu { 
        get { return plateauDeJeu; } 
        set { plateauDeJeu = value; } 
    }

    public Plateau(int x, int y)
    {
        this.plateauDeJeu = new char[x, y];
    }

    public void RemplirPlateau(char[,] plateau)
    {
        Random r = new Random();
        for (int i = 0; i < plateau.GetLength(0); i++)
        {
            for (int j = 0; j < plateau.GetLength(1); j++)
            {
                De de = new De();
                this.plateauDeJeu[i, j] = plateau[i, j];
            }
        }
    }
}