using System;
using System.Collections.Generic;
using System.IO;

namespace Projet
{
    public class Jeu
    {
        private Random r;
        private string dossier;
        private Dictionnaire dictionnaire;
        private string cheminLettres;
        private int[] poidsLettres;
        private int taille;
        private Joueur[] joueurs;
        private TimeSpan dureePartie;
        private TimeSpan dureeTour;

        public Jeu()
        {
            this.r = new Random();
            this.dossier = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents");
            this.taille = 4; // Taille par défaut du plateau
            this.dureePartie = TimeSpan.FromMinutes(6); // Durée par défaut de la partie
            this.dureeTour = TimeSpan.FromMinutes(1); // Durée par défaut d'un tour

        }

        public void Demarrer()
        {
            Console.Clear();
            Console.WriteLine("JEU DU BOOGLE\n");
            ChoisirLangue();
            ChoisirTaille();
            CreerJoueurs();
            ChoisirDurees();
            Partie();
            AfficherResultats();

        }

        public void ChoisirLangue()
        {
            string choix = "";
            while (choix != "1" && choix != "2")
            {
                Console.WriteLine("Choisissez la langue :");
                Console.WriteLine("1. Français");
                Console.WriteLine("2. Anglais");
                Console.Write("Votre choix : ");
                choix = Console.ReadLine();
                if (choix != null)
                {
                    choix = choix.Trim();
                }

            }

            Console.WriteLine("\nChargement du dictionnaire...");
            if (choix == "1")
            {
                this.dictionnaire = new Dictionnaire(Path.Combine(this.dossier, "MotsPossiblesFR.txt"), "Français");
                
                this.cheminLettres = Path.Combine(this.dossier, "Lettre_FR.txt");
                
            }
            else
            {
                this.dictionnaire = new Dictionnaire(Path.Combine(this.dossier, "MotsPossiblesEN.txt"), "Anglais");
                
                this.cheminLettres = Path.Combine(this.dossier, "Lettre_EN.txt");
                
            }

            this.poidsLettres = ChargerPoids(this.cheminLettres);
            Console.WriteLine("Dictionnaire en " + this.dictionnaire.Langue + " chargé : " + this.dictionnaire.NbMots + " mots.\n");


        }

        public void ChoisirTaille()
        {
            bool tailleValide = false;
            while (!tailleValide)
            {
                this.taille = LireEntier("Choisir la taille du plateau (entre 2 et 10, 4 par défaut) : ", 4, 2, 10);
                try 
                {
                    new Plateau(this.taille, this.cheminLettres, this.r); // Teste si la taille est valide
                    tailleValide = true;
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("Pas assez de lettres dans le fichier pour créer un plateau de cette taille. Veuillez choisir une taille plus petite.");
                }
            }
        }

        private void CreerJoueurs()
        {
            int nbJoueurs = LireEntier("Combien de joueurs ? : ", 2, 2, 10);
            this.joueurs = new Joueur[nbJoueurs];
            for (int i = 0; i < nbJoueurs; i++)
            {
                bool nomValide = false;
                while (!nomValide)
                {
                    Console.Write("Nom du joueur " + (i + 1) + " : ");
                    string nom = Console.ReadLine();
                    if (nom == null || nom.Trim().Length == 0)
                    {
                        Console.WriteLine("Le nom ne peut pas être vide. Veuillez entrer un nom valide.");
                    }
                    else
                    {
                        this.joueurs[i] = new Joueur(nom.Trim());
                        nomValide = true;
                    }
                }
            }
        }

        private void ChoisirDurees()
        {
            int minutes = LireEntier("Durée de la partie en minutes (6 par défaut) : ", 6, 1, 60);
            int secondes = LireEntier("Durée d'un tour en secondes (60 par défaut) : ", 60, 10, 600);
            this.dureePartie = TimeSpan.FromMinutes(minutes);
            this.dureeTour = TimeSpan.FromSeconds(secondes);
        }

        private void Partie()
        {
            DateTime debutPartie = DateTime.Now;
            int numJoueur = 0;
            while (DateTime.Now - debutPartie < this.dureePartie)
            {
                TimeSpan restePartie = this.dureePartie - (DateTime.Now - debutPartie);
                TimeSpan resteTour = this.dureeTour;

                if (restePartie < resteTour)
                {
                    resteTour = restePartie; 
                }

                JouerTour(this.joueurs[numJoueur], resteTour);
                numJoueur = (numJoueur + 1) % this.joueurs.Length;

                if (DateTime.Now - debutPartie < this.dureePartie)
                {
                    Console.WriteLine("\nAppuyer sur entrée pour passer au joueur suivant...");
                    Console.ReadLine();
                }
            }

            Console.WriteLine("\nTemps écoulé ! La partie est terminée.");
        }

        private void JouerTour(Joueur joueur, TimeSpan dureeTour)
        {
            Plateau plateau = new Plateau(this.taille, this.cheminLettres, this.r);
            List<string> motsDuTour = new List<string>();
            DateTime debutTour = DateTime.Now;

            Console.Clear();
            Console.WriteLine("C'est au tour de " + joueur.Nom + " !");
            Console.WriteLine("Vous avez " + dureeTour.TotalSeconds + " secondes pour trouver des mots sur le plateau.\n");

            Console.WriteLine(plateau.toString());

            while (DateTime.Now - debutTour < dureeTour)
            {
                int resteSecondes = (int)(dureeTour - (DateTime.Now - debutTour)).TotalSeconds;
                Console.Write("[" + resteSecondes + " s] Mot : ");
                string saisie = Console.ReadLine();

                // Le mot saisi après la fin du temps n'est pas compté
                if (DateTime.Now - debutTour >= dureeTour)
                {
                    Console.WriteLine("Temps écoulé ! Ce dernier mot n'est pas compté.");
                }
                else if (saisie != null)
                {
                    TesterMot(saisie.Trim().ToUpper(), joueur, plateau, motsDuTour);
                }
            }

            Console.WriteLine("\nFin du tour de " + joueur.Nom + ".\n");
        }

        private void TesterMot(string mot, Joueur joueur, Plateau plateau, List<string> motsDuTour)
        {
            if (mot.Length < 2)
            {
                Console.WriteLine("Le mot doit contenir au moins 2 lettres.");
            }
            else if (motsDuTour.Contains(mot))
            {
                Console.WriteLine("Vous avez déjà trouvé ce mot.");
            }
            else if (!this.dictionnaire.RechDichoRecursif(mot))
            {
                Console.WriteLine("Le mot n'est pas dans le dictionnaire.");
            }
            else if (!plateau.Test_Plateau(mot, this.dictionnaire))
            {
                Console.WriteLine("Le mot ne peut pas être formé sur le plateau.");
            }
            else
            {
                int points = CalculerScore(mot);
                motsDuTour.Add(mot);
                joueur.Add_Score(points);
                joueur.Add_Mot(mot);
                Console.WriteLine("Mot valide ! Vous gagnez " + points + " points.");
            }
        }

        private int CalculerScore(string mot)
        {
            int somme = 0;
            for (int i = 0; i < mot.Length; i++)
            {
                int position = mot[i] - 'A';
                if (position >= 0 && position < this.poidsLettres.Length)
                {
                    somme += this.poidsLettres[position];
                }
            }
            return somme;
        }

        private void AfficherResultats()
        {
            Console.WriteLine("\n---Résultats de la partie---");
            for (int i = 0; i < this.joueurs.Length; i++)
            {
                Console.WriteLine(this.joueurs[i].toString());
            }
            int meilleurScore = this.joueurs[0].Score;
            for (int i = 1; i < this.joueurs.Length; i++)
            {
                if (this.joueurs[i].Score > meilleurScore)
                {
                    meilleurScore = this.joueurs[i].Score;
                }
                
            }
            string gagnant = "";
            int nbGagnants = 0;
            for (int i = 0; i < this.joueurs.Length; i++)
            {
                if (this.joueurs[i].Score == meilleurScore)
                {
                    if (nbGagnants > 0)
                    {
                        gagnant += ", ";
                    }
                    gagnant += this.joueurs[i].Nom;
                    nbGagnants++;
                }
            }

            if (nbGagnants == 1)
            {
                Console.WriteLine("\nLe gagnant est " + gagnant + " avec " + meilleurScore + " points !");
            }
            else
            {
                Console.WriteLine("\nIl y a une égalité entre " + gagnant + " avec " + meilleurScore + " points !");
            }

            Console.WriteLine("\nCréation des nuages de mots...");
            NuageDeMots nuage = new NuageDeMots(this.r);
            string dossierNuages = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Nuages");

            for (int i = 0; i < this.joueurs.Length; i++)
            {
                string chemin = nuage.Generer(this.joueurs[i], dossierNuages);
                Console.WriteLine("Nuage de " + this.joueurs[i].Nom + " : " + chemin);

                // Ouvre l'image automatiquement
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(chemin) { UseShellExecute = true });
            }

            
        }

        private int LireEntier(string question, int defaut, int min, int max)
        {
            while (true)
            {
                Console.Write(question);
                string saisie = Console.ReadLine();

                if (saisie == null || saisie.Trim().Length == 0)
                {
                    return defaut;
                }

                int valeur;
                if (int.TryParse(saisie.Trim(), out valeur) && valeur >= min && valeur <= max)
                {
                    return valeur;
                }
                Console.WriteLine("Entrez un nombre entre " + min + " et " + max + ".");
            }
        }

        /// Lit le fichier de lettres (format : lettre,nombre,poids) et retourne le poids de chaque lettre.
        /// chemin : chemin du fichier de lettres.
        /// Retourne : tableau de 26 poids (case 0 pour A, ..., case 25 pour Z).
        private int[] ChargerPoids(string chemin)
        {
            if (!File.Exists(chemin))
            {
                throw new FileNotFoundException("Le fichier de lettres est introuvable : " + chemin);
            }

            int[] poids = new int[26];
            string[] lignes = File.ReadAllLines(chemin);

            for (int i = 0; i < lignes.Length; i++)
            {
                if (lignes[i].Trim().Length == 0)
                {
                    continue;
                }

                string[] morceaux = lignes[i].Split(',');
                int position = char.ToUpper(morceaux[0].Trim()[0]) - 'A';
                if (position >= 0 && position < 26 && morceaux.Length >= 3)
                {
                    poids[position] = int.Parse(morceaux[2].Trim());
                }
            }
            return poids;
        }

    }       
}