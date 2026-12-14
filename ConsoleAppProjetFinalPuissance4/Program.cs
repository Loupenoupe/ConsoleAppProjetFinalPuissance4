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
            for (int i = 0; i < nb_ligne; i++)
            {
                for (int j = 0; j < nb_colonne; j++)
                {
                    Console.Write(PlayerToChar(tab[i, j]) + " ");
                }
                Console.WriteLine();
            }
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

        static bool verifVictoire(int[,] tab)
        {
            return false;
        }

        static void Main(string[] args)
        {
            int[,] gameTab = NewGame(nb_ligne, nb_colonne);
            int player = 1;
            int choix = 0;

            while (choix != 3)
            {
                Console.WriteLine("\n1. Règles | 2. Jouer | 3. Quitter");
                choix = Convert.ToInt16(Console.ReadLine());

                switch (choix)
                {
                    case 1:
                        DisplayRules();
                        break;

                    case 2:
                        while (verifVictoire(gameTab) == false)
                        {
                            DisplayGame(gameTab);
                            Console.WriteLine($"Joueur {player} ({PlayerToChar(player)}), choisissez une colonne (0 à {nb_colonne - 1}) :");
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
                        break;

                    case 3:
                        Console.WriteLine("Fin de la partie.");
                        break;
                }
            }
        }
    }
}
