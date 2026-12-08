using System;

namespace Projet
{
    public class Joueur
{
    //Creation des attributs et constructeur
    private string nom;
    private int score;
    private List<string> lstMots;

    public string Nom 
    {
        get { return nom; }
        set { nom = value; }
    }
    public int Score 
    {
        get { return score; }
        set { score = value; }
    }
    public List<string> LstMots 
    {
        get { return lstMots; }
        set { lstMots = value; }
    }

    public Joueur(string nom)
    {
        this.nom = nom;
        this.score = 0;
        this.lstMots = new List<string>();
    }
    
    //Creation des methodes imposees
    public bool Contain(string mot)
    {
        if (mot == null || mot.Length == 0)
        {
            return false;
        }
        else 
        {
            return lstMots.Contains(mot);
        }
    }

    public void AjouterMot(string mot)
    {
        if (mot != null && mot.Length != 0 && !Contain(mot))
        {
            lstMots.Add(mot);
            score += mot.Length;
        }
    } 
     
    public override string ToString()
    {
        return $"Nom: {nom}, Score: {score}, Mots: {string.Join(", ", lstMots)}";
    } 
} 
}