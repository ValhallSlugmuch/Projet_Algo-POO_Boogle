using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;

namespace Projet
{
    /// Classe qui crée l'image "nuage de mots" d'un joueur à la fin de la partie (exercice 6).
    /// Plus un mot est important, plus il est écrit gros.
    /// Importance d'un mot = nombre d'occurrences x longueur du mot
    /// (un mot long trouvé plusieurs fois est le plus mis en valeur).
    /// Les mots sont placés en spirale à partir du centre de l'image, sans se chevaucher.
    public class NuageDeMots
    {
        /// Largeur de l'image en pixels.
        private const int LARGEUR = 900;

        /// Hauteur de l'image en pixels.
        private const int HAUTEUR = 600;

        /// Hauteur réservée au titre en haut de l'image.
        private const int HAUTEUR_TITRE = 60;

        /// Taille de police du mot le moins important.
        private const float TAILLE_MIN = 18f;

        /// Taille de police du mot le plus important.
        private const float TAILLE_MAX = 70f;

        /// Espace minimal (en pixels) entre deux mots.
        private const float MARGE = 4f;

        /// Générateur aléatoire unique du jeu (pour les couleurs et le départ de la spirale).
        private Random r;

        /// Rectangles déjà occupés par des mots dans l'image en cours.
        private List<RectangleF> zonesOccupees;

        /// Couleurs utilisées pour les mots.
        private Color[] couleurs =
        {
            Color.FromArgb(31, 119, 180),
            Color.FromArgb(214, 39, 40),
            Color.FromArgb(44, 160, 44),
            Color.FromArgb(148, 103, 189),
            Color.FromArgb(255, 127, 14),
            Color.FromArgb(23, 128, 128),
            Color.FromArgb(140, 86, 75)
        };

        /// Constructeur.
        /// r : le générateur aléatoire unique du jeu.
        public NuageDeMots(Random r)
        {
            this.r = r;
            this.zonesOccupees = new List<RectangleF>();
        }

        /// Crée l'image du nuage de mots d'un joueur et l'enregistre au format PNG.
        /// joueur : le joueur dont on dessine les mots.
        /// dossier : le dossier où enregistrer l'image (créé s'il n'existe pas).
        /// Retourne : le chemin complet de l'image créée.
        public string Generer(Joueur joueur, string dossier)
        {
            this.zonesOccupees.Clear();

            // 1. Copie des mots et de leur importance dans deux tableaux
            int nbMots = joueur.MotsTrouves.Count;
            string[] mots = new string[nbMots];
            int[] importances = new int[nbMots];
            int k = 0;
            foreach (KeyValuePair<string, int> element in joueur.MotsTrouves)
            {
                mots[k] = element.Key;
                importances[k] = element.Value * element.Key.Length;
                k++;
            }

            // 2. Tri par importance décroissante : les gros mots sont placés en premier, au centre
            TrierParImportance(mots, importances);

            // 3. Dessin de l'image
            Bitmap image = new Bitmap(LARGEUR, HAUTEUR);
            Graphics g = Graphics.FromImage(image);
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            DessinerTitre(g, joueur);

            if (nbMots == 0)
            {
                Font police = new Font("Arial", 28f, FontStyle.Italic, GraphicsUnit.Pixel);
                g.DrawString("Aucun mot trouvé", police, Brushes.Gray, LARGEUR / 2 - 120, HAUTEUR / 2);
                police.Dispose();
            }
            else
            {
                int importanceMax = importances[0];
                int importanceMin = importances[nbMots - 1];

                for (int i = 0; i < nbMots; i++)
                {
                    float taille = CalculerTaille(importances[i], importanceMin, importanceMax);
                    DessinerMot(g, mots[i], taille);
                }
            }

            // 4. Enregistrement
            Directory.CreateDirectory(dossier);
            string chemin = Path.Combine(dossier, "Nuage_" + NomDeFichierValide(joueur.Nom) + ".png");
            image.Save(chemin, ImageFormat.Png);

            g.Dispose();
            image.Dispose();
            return chemin;
        }

        /// Écrit le nom et le score du joueur en haut de l'image.
        /// g : la surface de dessin.
        /// joueur : le joueur.
        private void DessinerTitre(Graphics g, Joueur joueur)
        {
            Font police = new Font("Arial", 26f, FontStyle.Bold, GraphicsUnit.Pixel);
            string titre = joueur.Nom + " - " + joueur.Score + " points";
            SizeF dimension = g.MeasureString(titre, police);
            g.DrawString(titre, police, Brushes.Black, (LARGEUR - dimension.Width) / 2, 15);
            g.DrawLine(Pens.LightGray, 20, HAUTEUR_TITRE - 5, LARGEUR - 20, HAUTEUR_TITRE - 5);
            police.Dispose();
        }

        /// Cherche une place libre pour un mot et le dessine s'il en trouve une.
        /// g : la surface de dessin.
        /// mot : le mot à dessiner.
        /// taille : la taille de police en pixels.
        private void DessinerMot(Graphics g, string mot, float taille)
        {
            Font police = new Font("Arial", taille, FontStyle.Bold, GraphicsUnit.Pixel);
            SizeF dimension = g.MeasureString(mot, police);

            RectangleF place;
            if (TrouverPlace(dimension, out place))
            {
                Color couleur = this.couleurs[this.r.Next(this.couleurs.Length)];
                SolidBrush pinceau = new SolidBrush(couleur);
                g.DrawString(mot, police, pinceau, place.X, place.Y);
                pinceau.Dispose();

                this.zonesOccupees.Add(place);
            }
            // Si aucune place n'est trouvée (image pleine), le mot n'est pas dessiné

            police.Dispose();
        }

        /// Cherche une place libre pour un rectangle de la dimension donnée,
        /// en avançant sur une spirale qui part du centre de l'image.
        /// dimension : largeur et hauteur du mot.
        /// place : le rectangle trouvé (si la méthode retourne true).
        /// Retourne : true si une place a été trouvée, false sinon.
        private bool TrouverPlace(SizeF dimension, out RectangleF place)
        {
            float centreX = LARGEUR / 2f;
            float centreY = (HAUTEUR + HAUTEUR_TITRE) / 2f;
            double angleDepart = this.r.NextDouble() * 2 * Math.PI;   // chaque mot part dans une direction différente
            double angle = 0;

            while (angle < 400)
            {
                double rayon = 3 * angle;   // spirale d'Archimède : le rayon grandit avec l'angle
                float x = (float)(centreX + rayon * Math.Cos(angle + angleDepart) - dimension.Width / 2);
                float y = (float)(centreY + rayon * Math.Sin(angle + angleDepart) - dimension.Height / 2);
                RectangleF essai = new RectangleF(x, y, dimension.Width, dimension.Height);

                if (EstDansImage(essai) && !Chevauche(essai))
                {
                    place = essai;
                    return true;
                }
                angle += 0.1;
            }

            place = RectangleF.Empty;
            return false;
        }

        /// Teste si un rectangle est entièrement dans la zone de dessin (sous le titre).
        private bool EstDansImage(RectangleF rectangle)
        {
            return rectangle.Left >= MARGE
                && rectangle.Top >= HAUTEUR_TITRE
                && rectangle.Right <= LARGEUR - MARGE
                && rectangle.Bottom <= HAUTEUR - MARGE;
        }

        /// Teste si un rectangle chevauche l'un des mots déjà placés.
        private bool Chevauche(RectangleF rectangle)
        {
            for (int i = 0; i < this.zonesOccupees.Count; i++)
            {
                RectangleF zone = this.zonesOccupees[i];
                RectangleF zoneAvecMarge = new RectangleF(zone.X - MARGE, zone.Y - MARGE, zone.Width + 2 * MARGE, zone.Height + 2 * MARGE);
                if (zoneAvecMarge.IntersectsWith(rectangle))
                {
                    return true;
                }
            }
            return false;
        }

        /// Calcule la taille de police d'un mot à partir de son importance :
        /// le moins important a TAILLE_MIN, le plus important a TAILLE_MAX, les autres entre les deux.
        private float CalculerTaille(int importance, int importanceMin, int importanceMax)
        {
            if (importanceMax == importanceMin)
            {
                return (TAILLE_MIN + TAILLE_MAX) / 2;   // tous les mots ont la même importance
            }
            float proportion = (float)(importance - importanceMin) / (importanceMax - importanceMin);
            return TAILLE_MIN + proportion * (TAILLE_MAX - TAILLE_MIN);
        }

        /// Trie les mots par importance décroissante (tri par insertion),
        /// en déplaçant les deux tableaux en même temps.
        private void TrierParImportance(string[] mots, int[] importances)
        {
            for (int i = 1; i < mots.Length; i++)
            {
                string mot = mots[i];
                int importance = importances[i];
                int j = i - 1;

                while (j >= 0 && importances[j] < importance)
                {
                    mots[j + 1] = mots[j];
                    importances[j + 1] = importances[j];
                    j--;
                }
                mots[j + 1] = mot;
                importances[j + 1] = importance;
            }
        }

        /// Remplace dans le nom du joueur les caractères interdits dans un nom de fichier.
        private string NomDeFichierValide(string nom)
        {
            char[] interdits = Path.GetInvalidFileNameChars();
            string resultat = "";
            for (int i = 0; i < nom.Length; i++)
            {
                if (Array.IndexOf(interdits, nom[i]) >= 0 || nom[i] == ' ')
                {
                    resultat += "_";
                }
                else
                {
                    resultat += nom[i];
                }
            }
            return resultat;
        }
    }
}