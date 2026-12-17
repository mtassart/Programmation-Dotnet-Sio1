namespace puissance_4
{
    internal class Program
    {
        class Puissance4
        {
            // Dimensions de la grille
            static int nbLignes;
            static int nbColonnes;

            // Tableau de jeu
            static int[,] gameTab;

            // Compteur des victoires
            static int victoireJoueur1 = 0;
            static int victoireJoueur2 = 0;


            // Choisir la taille de la grille
            static void ChoisirTailleGrille()
            {
                Console.WriteLine("=== TAILLE DE LA GRILLE ===");

                // Demande le nombre de lignes
                do
                {
                    Console.Write("Choisissez le nombre de lignes (4 à 20) : ");

                } while (!int.TryParse(Console.ReadLine(), out nbLignes)
                         || nbLignes < 4 || nbLignes > 20);

                // Demande le nombre de colonnes
                do
                {
                    Console.Write("Choisissez le nombre de colonnes (4 à 20) : ");

                } while (!int.TryParse(Console.ReadLine(), out nbColonnes)
                         || nbColonnes < 4 || nbColonnes > 20);

                // Création de la grille avec les dimensions choisies
                gameTab = new int[nbLignes, nbColonnes];
            }


            // Afficher la grille de jeu
            static void AfficherGrille()
            {
                Console.Clear();

                Console.WriteLine("=== PUISSANCE 4 ===\n");

                // Parcourt toutes les lignes
                for (int i = 0; i < gameTab.GetLength(0); i++)
                {
                    // Parcourt toutes les colonnes
                    for (int j = 0; j < gameTab.GetLength(1); j++)
                    {
                        Console.Write("| ");

                        // Case vide
                        if (gameTab[i, j] == 0)
                        {
                            Console.Write(". ");
                        }

                        // Joueur 1 en rouge
                        else if (gameTab[i, j] == 1)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("X ");
                            Console.ResetColor();
                        }

                        // Joueur 2 en jaune
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write("O ");
                            Console.ResetColor();
                        }
                    }

                    Console.WriteLine("|");
                }

                Console.WriteLine("-----------------------------");

                // Affiche les numéros des colonnes
                for (int j = 1; j <= gameTab.GetLength(1); j++)
                {
                    Console.Write(" " + j + " ");
                }

                Console.WriteLine();
            }


            // Placer un jeton dans une colonne
            static bool Jouer(int colonne, int joueur)
            {
                // Parcourt la colonne de bas en haut
                for (int ligne = gameTab.GetLength(0) - 1;
                     ligne >= 0; ligne--)
                {
                    // Vérifie si la case est vide
                    if (gameTab[ligne, colonne] == 0)
                    {
                        // Place le jeton
                        gameTab[ligne, colonne] = joueur;

                        return true;
                    }
                }

                // La colonne est pleine
                return false;
            }


            // Vérifier si un joueur a aligné 4 jetons
            static bool VerifierVictoire(int joueur)
            {
                // Les 4 directions à vérifier
                int[,] directions =
                {
                    { 0, 1 },   // Horizontale
                    { 1, 0 },   // Verticale
                    { 1, 1 },   // Diagonale descendante
                    { 1, -1 }   // Diagonale montante
                };

                // Parcourt toutes les cases
                for (int i = 0; i < gameTab.GetLength(0); i++)
                {
                    for (int j = 0; j < gameTab.GetLength(1); j++)
                    {
                        // Vérifie si la case appartient au joueur
                        if (gameTab[i, j] == joueur)
                        {
                            // Parcourt les 4 directions
                            for (int d = 0; d < 4; d++)
                            {
                                int compteur = 1;

                                int directionLigne = directions[d, 0];
                                int directionColonne = directions[d, 1];

                                // Vérifie les 3 cases suivantes
                                for (int k = 1; k < 4; k++)
                                {
                                    int nouvelleLigne =
                                        i + k * directionLigne;

                                    int nouvelleColonne =
                                        j + k * directionColonne;

                                    // Vérifie les limites de la grille
                                    if (nouvelleLigne >= 0 &&
                                        nouvelleLigne < gameTab.GetLength(0) &&
                                        nouvelleColonne >= 0 &&
                                        nouvelleColonne < gameTab.GetLength(1) &&
                                        gameTab[nouvelleLigne, nouvelleColonne] == joueur)
                                    {
                                        compteur++;
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }

                                // Si 4 jetons sont alignés
                                if (compteur == 4)
                                {
                                    return true;
                                }
                            }
                        }
                    }
                }

                return false;
            }


            // Vérifier si la grille est pleine
            static bool IsGridFull()
            {
                // Parcourt toutes les lignes
                for (int i = 0; i < gameTab.GetLength(0); i++)
                {
                    // Parcourt toutes les colonnes
                    for (int j = 0; j < gameTab.GetLength(1); j++)
                    {
                        // Si une case est vide
                        if (gameTab[i, j] == 0)
                        {
                            return false;
                        }
                    }
                }

                // Toutes les cases sont occupées
                return true;
            }


            static void Main(string[] args)
            {
                // Choisir la taille de la grille
                ChoisirTailleGrille();

                int joueur;
                bool revanche = true;

                // Boucle pour recommencer une partie
                while (revanche)
                {
                    // Réinitialise la grille
                    gameTab = new int[nbLignes, nbColonnes];

                    // Le joueur 1 commence
                    joueur = 1;

                    bool partieTerminee = false;

                    // Boucle principale du jeu
                    while (!partieTerminee)
                    {
                        // Affiche la grille
                        AfficherGrille();

                        // Affiche le joueur actuel
                        Console.WriteLine(
                            $"Joueur {joueur} ({(joueur == 1 ? "X" : "O")})");

                        int colonne;
                        bool coupValide = false;

                        // Redemande une colonne tant que le coup est invalide
                        do
                        {
                            Console.Write(
                                "Choisissez une colonne (1 à " +
                                gameTab.GetLength(1) + ") : ");

                            // Vérifie la saisie
                            if (int.TryParse(Console.ReadLine(), out colonne) &&
                                colonne >= 1 &&
                                colonne <= gameTab.GetLength(1))
                            {
                                // Essaie de placer le jeton
                                coupValide = Jouer(colonne - 1, joueur);

                                if (!coupValide)
                                {
                                    Console.WriteLine("Colonne pleine !");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Colonne invalide !");
                            }

                        } while (!coupValide);


                        // Vérifie si le joueur a gagné
                        if (VerifierVictoire(joueur))
                        {
                            AfficherGrille();

                            Console.WriteLine(
                                $"Le joueur {joueur} a gagné !");

                            // Ajoute une victoire au joueur
                            if (joueur == 1)
                            {
                                victoireJoueur1++;
                            }
                            else
                            {
                                victoireJoueur2++;
                            }

                            partieTerminee = true;
                        }

                        // Vérifie si la grille est pleine
                        else if (IsGridFull())
                        {
                            AfficherGrille();

                            Console.WriteLine("Match nul !");

                            partieTerminee = true;
                        }

                        // Change de joueur
                        else
                        {
                            joueur = joueur == 1 ? 2 : 1;
                        }
                    }


                    // Affiche le score
                    Console.WriteLine("\n=== SCORE ===");

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(
                        "Victoires du joueur 1 : " + victoireJoueur1);

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine(
                        "Victoires du joueur 2 : " + victoireJoueur2);

                    Console.ResetColor();


                    // Demande une revanche
                    string reponse;

                    do
                    {
                        Console.WriteLine(
                            "\nVoulez-vous faire une revanche ? (O/N)");

                        reponse = Console.ReadLine().ToUpper();

                    } while (reponse != "O" && reponse != "N");

                    if (reponse == "N")
                    {
                        revanche = false;
                    }
                }

                Console.WriteLine("\nFin de la partie !");
                Console.ReadKey();
            }
        }
    }
}