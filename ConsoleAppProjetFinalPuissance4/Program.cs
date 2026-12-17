namespace ConsoleAppProjetFinalPuissance4
{
    internal class Program
    {
        const int nb_colonne = 7;
        const int nb_ligne = 6;

        static void DisplayRules()
        {
            Console.WriteLine("\n=== RÈGLES DU PUISSANCE 4 ===");
            Console.WriteLine("- But du jeu : Aligner 4 pions de sa couleur (X ou O) horizontalement, verticalement ou en diagonale.");
            Console.WriteLine("- Déroulement : Chacun leur tour, les joueurs choisissent une colonne (de 0 à 6).");
            Console.WriteLine("- Gravité : Le pion tombe tout en bas de la colonne choisie.");
            Console.WriteLine("- Fin de partie : Le premier qui aligne 4 pions gagne. Si la grille est pleine sans gagnant, il y a match nul.");
            Console.WriteLine("=============================\n");
        }

        static int[,] NewGame(int nb_ligne, int nb_colonne)
        {
            int[,] gameTab = new int[nb_ligne, nb_colonne];
            for (int i = 0; i < nb_ligne; i++)
            {
                for (int j = 0; j < nb_colonne; j++)
                {
                    gameTab[i, j] = 0;
                }
            }
            return gameTab;
        }

        static char PlayerToChar(int player)
        {
            if (player == 1) return 'X';
            else if (player == 2) return 'O';
            else return '.';
        }

        static void DisplayGame(int[,] tab)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("         \x1b[4mPUISSANCE 4\x1b[0m\n");
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.Write(" ");
            for (int j = 0; j < nb_colonne; j++)
            {
                Console.Write($" {j}  ");
            }
            Console.WriteLine();
            Console.Write("+");
            for (int j = 0; j < nb_colonne; j++)
            {
                Console.Write("---+");
            }
            Console.WriteLine();
            for (int i = 0; i < nb_ligne; i++)
            {
                Console.Write("|");
                for (int j = 0; j < nb_colonne; j++)
                {
                    char pion = PlayerToChar(tab[i, j]);
                    Console.Write(" ");
                    if (pion == 'X')
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                    }
                    else if (pion == 'O')
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    Console.Write(pion);
                    Console.ResetColor();
                    Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.Write(" |");
                }
                Console.WriteLine();
                Console.Write("+");
                for (int j = 0; j < nb_colonne; j++)
                {
                    Console.Write("---+");
                }
                Console.WriteLine();
            }
            Console.ResetColor();
        }

        static int NextPlayer(int player)
        {
            return (player == 1) ? 2 : 1;
        }

        static bool IsFull(int[,] tab, int colonne)
        {
            for (int i = 0; i < nb_ligne; i++)
            {
                if (tab[i, colonne] == 0)
                {
                    return false;
                }
            }
            return true;
        }

        static bool IsGridFull(int[,] tab)
        {
            for (int j = 0; j < nb_colonne; j++)
            {
                if (!IsFull(tab, j))
                {
                    return false;
                }
            }
            return true;
        }

        static int[,] PlayColumn(int[,] tab, int colonne, int player)
        {
            if (!IsFull(tab, colonne))
            {
                for (int i = nb_ligne - 1; i >= 0; i--)
                {
                    if (tab[i, colonne] == 0)
                    {
                        tab[i, colonne] = player;
                        return tab;
                    }
                }
            }
            else
            {
                Console.WriteLine("Cette colonne est pleine !");
            }
            return tab;
        }

        static bool VerticalAlign(int[,] gameTab)
        {
            int nbLignes = gameTab.GetLength(0);
            int nbColonnes = gameTab.GetLength(1);
            for (int col = 0; col < nbColonnes; col++)
            {
                int compteurJ1 = 0;
                int compteurJ2 = 0;
                for (int ligne = 0; ligne < nbLignes; ligne++)
                {
                    if (gameTab[ligne, col] == 1)
                    {
                        compteurJ1++;
                        compteurJ2 = 0;
                    }
                    else if (gameTab[ligne, col] == 2)
                    {
                        compteurJ2++;
                        compteurJ1 = 0;
                    }
                    else
                    {
                        compteurJ1 = 0;
                        compteurJ2 = 0;
                    }
                    if (compteurJ1 >= 4 || compteurJ2 >= 4) return true;
                }
            }
            return false;
        }

        static bool HorizontalAlign(int[,] gameTab)
        {
            int nbLignes = gameTab.GetLength(0);
            int nbColonnes = gameTab.GetLength(1);
            for (int ligne = 0; ligne < nbLignes; ligne++)
            {
                int compteurJ1 = 0;
                int compteurJ2 = 0;
                for (int col = 0; col < nbColonnes; col++)
                {
                    if (gameTab[ligne, col] == 1)
                    {
                        compteurJ1++;
                        compteurJ2 = 0;
                    }
                    else if (gameTab[ligne, col] == 2)
                    {
                        compteurJ2++;
                        compteurJ1 = 0;
                    }
                    else
                    {
                        compteurJ1 = 0;
                        compteurJ2 = 0;
                    }
                    if (compteurJ1 >= 4 || compteurJ2 >= 4) return true;
                }
            }
            return false;
        }

        static bool DiagonaleDroiteAlign(int[,] gameTab)
        {
            int nbLignes = gameTab.GetLength(0);
            int nbColonnes = gameTab.GetLength(1);
            for (int ligne = 3; ligne < nbLignes; ligne++)
            {
                for (int col = 0; col <= nbColonnes - 4; col++)
                {
                    int pion = gameTab[ligne, col];
                    if (pion != 0 && pion == gameTab[ligne - 1, col + 1] && pion == gameTab[ligne - 2, col + 2] && pion == gameTab[ligne - 3, col + 3])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool DiagonaleGaucheAlign(int[,] gameTab)
        {
            int nbLignes = gameTab.GetLength(0);
            int nbColonnes = gameTab.GetLength(1);
            for (int ligne = 3; ligne < nbLignes; ligne++)
            {
                for (int col = 3; col < nbColonnes; col++)
                {
                    int pion = gameTab[ligne, col];
                    if (pion != 0 && pion == gameTab[ligne - 1, col - 1] && pion == gameTab[ligne - 2, col - 2] && pion == gameTab[ligne - 3, col - 3])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        static bool verifVictoire(int[,] tab)
        {
            if (VerticalAlign(tab) || HorizontalAlign(tab) || DiagonaleDroiteAlign(tab) || DiagonaleGaucheAlign(tab))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        static bool VerifEgalite(int[,] tab)
        {
            return IsGridFull(tab) && !verifVictoire(tab);
        }

        static void Main(string[] args)
        {
            int choix = 0;
            while (choix != 3)
            {
                Console.Clear();
                int[,] gameTab = NewGame(nb_ligne, nb_colonne);
                int player = 1;
                Console.WriteLine("1. Règles | 2. Jouer | 3. Quitter\n");
                choix = Convert.ToInt16(Console.ReadLine());
                switch (choix)
                {
                    case 1:
                        Console.Clear();
                        DisplayRules();
                        Console.WriteLine("\n\nAppuyez sur entrer pour retourner au menu...");
                        Console.ReadLine();
                        break;
                    case 2:
                        while (!verifVictoire(gameTab) && !VerifEgalite(gameTab))
                        {
                            Console.Clear();
                            DisplayGame(gameTab);
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine($"\n\nJoueur {player} ({PlayerToChar(player)}), choisissez une colonne (0 à {nb_colonne - 1}) :");
                            Console.ResetColor();
                            int col = Convert.ToInt16(Console.ReadLine());
                            if (col >= 0 && col < nb_colonne && !IsFull(gameTab, col))
                            {
                                gameTab = PlayColumn(gameTab, col, player);
                                player = NextPlayer(player);
                            }
                            else
                            {
                                Console.WriteLine("Colonne invalide ou pleine, rejouez !");
                            }

                        }
                        Console.Clear();
                        DisplayGame(gameTab);
                        Console.WriteLine("Felicitations, vous avez gagné !\n\n");
                        Console.WriteLine("Appuyez sur entrer pour retourner au menu...");
                        Console.ReadLine();
                        break;
                    case 3:
                        Console.Clear();
                        Console.WriteLine("Vous avez quitté le jeu...");
                        Environment.Exit(1);
                        break;
                }
            }

        }
    }
}
