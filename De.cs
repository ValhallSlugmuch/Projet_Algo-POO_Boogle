using System;
using System.Collections.Generic;

namespace Projet
{
    /// Classe qui représente un dé
    /// Un dé possède 6 faces, chacune avec une lettre différente, et une face visible tirée au hasard parmi ces 6 faces.
    public class De
    {

        /// Nombre de faces d'un dé.
        private const int nbFaces = 6;

        /// Tableau des 6 lettres du dé.
        private char[] faces;

        /// Face visible du dé.
        private char faceVisible;

        
       
        /// Constructeur : crée un dé en tirant au hasard 6 lettres différentes dans la réserve de lettres, construite à partir du fichier Lettres.txt.
        /// Chaque lettre tirée est retirée de la réserve. 

        public De(List<char> reserve, Random r)
        {
            if (CompterLettresDifferentes(reserve) < nbFaces)
            {
                throw new InvalidOperationException("La réserve ne contient pas assez de lettres différentes pour créer un dé.");
            }

            this.faces = new char[nbFaces];
            int nbFacesRemplies = 0;

            while (nbFacesRemplies < nbFaces)
            {
                int indice = r.Next(reserve.Count);
                char lettre = reserve[indice];

                // Chaque face doit porter une lettre différente
                if (!EstDejaSurLeDe(lettre, nbFacesRemplies)) // Si la lettre n'est pas déjà sur le dé, on l'ajoute et on la retire de la réserve
                {
                    this.faces[nbFacesRemplies] = lettre;
                    reserve.RemoveAt(indice);
                    nbFacesRemplies++;
                }
            }

            Lance(r); // On tire au hasard la face visible du dé parmi les 6 faces
        }

    

        /// Face visible du dé.
        public char FaceVisible
        {
            get { return this.faceVisible; }
        }

        /// Les 6 faces du dé.
        public char[] Faces
        {
            get { return this.faces; }
        }

        /// Lance le dé : tire au hasard une face parmi les 6 faces.
        /// Cette face devient la face visible.
    
        public void Lance(Random r)
        {
            int indice = r.Next(nbFaces);
            this.faceVisible = this.faces[indice];
        }

        /// Retourne une chaîne de caractères qui décrit le dé.
       
        public string toString()
        {
            string description = "Dé : ";
            for (int i = 0; i < nbFaces; i++)
            {
                description += this.faces[i] + " ";
            }
            description += "| Face visible : " + this.faceVisible;
            return description;
        }

        /// Teste si une lettre est déjà présente sur les premières faces du dé.
        /// On va tester "lettre" sur les "nbFaces" premières faces du dé.
        /// La fonction retourne true si la lettre est déjà présente, false sinon.
        private bool EstDejaSurLeDe(char lettre, int nbFaces)
        {
            for (int i = 0; i < nbFaces; i++)
            {
                if (this.faces[i] == lettre)
                {
                    return true;
                }
            }
            return false;
        }

        /// Compte le nombre de lettres différentes dans la réserve.

       
        private int CompterLettresDifferentes(List<char> reserve)
        {
            bool[] presente = new bool[26];
            int compteur = 0;

            for (int i = 0; i < reserve.Count; i++)
            {
                int position = reserve[i] - 'A'; 
                if (position >= 0 && position < 26 && !presente[position])
                {
                    presente[position] = true;
                    compteur++;
                }
            }
            return compteur;
        }

    }
}