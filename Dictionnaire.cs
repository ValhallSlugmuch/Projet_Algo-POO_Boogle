using System;
using System.IO;

public class Dictionnaire
{
    private string[] mots;
    private string langue;

    public string[] Mots{get{return mots;} set{mots=value;}}
    public string Langue{get{return langue;} set{langue=value;}}
}