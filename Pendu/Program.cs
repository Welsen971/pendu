using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pendu
{
    class Program
    {
        const int NB_MAX_ERREURS = 5;
        static string[] motInconnu;
        static string motATrouver;
        static int nbErreurs = 0;
        static string choix = string.Empty;

        static void Main(string[] args)
        {   
            char userInput; // la lettre que saisie l'utilisateur
            string randomWord;
            do
            {
                nbErreurs = 0;
                randomWord = GenererMotAleatoire();
                motATrouver = randomWord;
                do
                {
                    //--- AFFICHAGE PRINCIPAL ---//
                    AfficherMainUI();
                    Console.WriteLine(Environment.NewLine);
                    Console.WriteLine("Enter a letter :");
                    userInput = Console.ReadKey(true).KeyChar;

                    //--- TRAITEMENT PRINCIPAL ---//
                    //Si on trouve une lettre, on en récupère l'index sinon on incrémente le nombre d'erreur
                    char[] mot = randomWord.ToCharArray();
                    if (!estPresent(randomWord, userInput))
                    { nbErreurs++; }
                    else
                    {
                        //Pour trouver plusieurs indices d'une même lettre
                        for (int i = 0; i < randomWord.Length; i++)
                        {
                            if (randomWord[i] == userInput)
                            {
                                RemplacerLettre(i, userInput);
                            }
                        }
                    }
                    //Tant qu'il n'a pas gagné, ou perdu, le jeu continue
                } while (nbErreurs < NB_MAX_ERREURS && Gagner() == false);

                if (nbErreurs == NB_MAX_ERREURS) //Le joueur à perdu 
                {
                    AfficherMainUI();
                    Console.WriteLine(Environment.NewLine);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("-- YOU LOST :( -- !");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("The word was : " + motATrouver);
                    Console.WriteLine("Try again ?(y/n)");
                    choix = Console.ReadLine();
                }
                else if(Gagner() == true) //Le joueur à gagné
                {
                    AfficherMainUI();
                    Console.WriteLine(Environment.NewLine);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("-- YAY YOU WON -- !");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Try again ?(y/n)");
                    choix = Console.ReadLine();
                }
            } while (choix != "n" && choix != "N");

            Environment.Exit(0);
        }

        /// <summary>
        /// Choisit un mot au hasard à partir d'une liste de mot provenant d'un fichier texte.
        /// </summary>
        /// <returns>Un mot choisi aléatoirement</returns>
        static private string GenererMotAleatoire()
        {
            List<string> listeMots = new List<string>(); //La liste des mots du fichier
            StreamReader sr = new StreamReader("lista-ro.txt");
            Random takeRandomWord = new Random();
            string randomWord = string.Empty;         
            
            do
            {
                //chaque contenu de la ligne courant est un élément de la liste
                listeMots.Add(sr.ReadLine());
            } while (!sr.EndOfStream);

            //On prend un mot au hasard dans la liste de mots
            int randomIndex = takeRandomWord.Next(listeMots.Count);
            randomWord = listeMots[randomIndex];

            //on crée la liste de caractères inconnu qui à le meme nombre de place de vide 
            //que le nombre de caractere dans la chaine de caractere du mot à trouver
            motInconnu = new string[randomWord.Count()];
            for (int i = 0; i < motInconnu.Length; i++)
            {
                motInconnu[i] = "_";
            }

            return randomWord;
        }

        #region Traitement de la vérification

        /// <summary>
        /// Indique si l'utilisateur à gagné ou doit continuer à jouer
        /// </summary>
        /// <returns>le joueur à gagné (true), le joueur n'a pas encore gagné(false)</returns>
        private static bool Gagner()
        {
            bool retour = false;
            string leMot = string.Empty;
            for (int i = 0; i < motInconnu.Length; i++)
            {
                //on crée une chaine de caractère à partir du tableau de mot trouvés
                leMot = leMot + motInconnu[i];
            }
            if (leMot == motATrouver)
            { retour = true; }
            return retour;
        }

        /// <summary>
        /// Vérifie si le caractère saisie est présent dans le mot à trouver
        /// <param name="mot">Le mot à trouver sous forme de chaîne de caractères</param>
        /// <param name="caractere">Le caractère saisi à vérifier</param>
        /// <returns>Indique si la lettre saisie est présente(true) ou absente(false)</returns>
        private static bool estPresent(string mot, char caractere)
        {
            bool retour = false;
            foreach (char item in mot)
            {
                if (item == caractere)
                { retour = true; }
            }
            return retour;
        }
        #endregion

        #region Mise à jour de l'affichage

        /// <summary>
        /// Affiche l'interface de jeu principale
        /// </summary>
        private static void AfficherMainUI()
        {
            Console.Clear();
            Console.WriteLine("-- Hangman by Welsen --");
            afficherPendu(nbErreurs);
            //Console.WriteLine("Mot à trouver : {0}", motATrouver);
            ShowProgress();
        }

        /// <summary>
        /// Remplace la lettre à l'index donnée dans le tableau de mot inconnu
        /// </summary>
        /// <param name="index">L'index du caractère à remplacer</param>
        /// <param name="lettre">La lettre à placer</param>
        private static void RemplacerLettre(int index, char lettre)
        {
            motInconnu[index] = lettre.ToString();
        }

        /// <summary>
        /// Affiche les données du tableau motInconnu qui contient
        /// des lettres trouvées et des lettres "masquées".
        /// Au fur et à mesure que l'utilisateur découvre des lettres,
        /// le tableau est mis à jour.
        /// </summary>
        public static void ShowProgress()
        {
            for (int i = 0; i < motInconnu.Length; i++)
            {
                Console.Write(" "+motInconnu[i]+" ");
            }
        }

        /// <summary>
        /// Affiche un dessin d'un pendu plus ou moins avancé en fonction du nombre d'erreurs commises
        /// </summary>
        /// <param name="nbErreurs">Le nombre d'erreurs faite par l'utilisateur </param>
        private static void afficherPendu(int nbErreurs)
        {
            Console.WriteLine("number of errors : " + nbErreurs + "/" + NB_MAX_ERREURS);
            //Première ligne
            if (nbErreurs < 2)
                Console.WriteLine();
            else
                Console.WriteLine("   _____");
            //Deuxième ligne
            if (nbErreurs > 0)
                Console.Write("   |");
            if (nbErreurs > 1)
                Console.Write("/");
            if (nbErreurs > 2)
                Console.Write("  |");
            Console.WriteLine();
            //Troisième ligne
            if (nbErreurs > 0)
                Console.Write("   |");
            if (nbErreurs > 2)
                Console.Write("   o");
            Console.WriteLine();
            //Quatrième ligne
            if (nbErreurs > 0)
                Console.Write("   |");
            if (nbErreurs > 3)
                Console.Write("  /X\\");
            Console.WriteLine();
            //Cinquième ligne
            if (nbErreurs > 0)
                Console.Write("   |");
            if (nbErreurs > 4)
                Console.Write("  / \\");
            Console.WriteLine();
            //Sixième ligne
            if (nbErreurs == 0)
                Console.Write("_____________");
            else
                Console.Write("___|_________");
            Console.WriteLine();
        }
        #endregion
    }
}
