
namespace puissance_4
{
    internal class Program
    {
        class Puissance4
        {
            // Création d'un tableau de 6 lignes et 7 colonnes.
            static int[,] gameTab = new int[6, 7];

            //afficher la grille de jeu
            static void AfficherGrille()
            {
                // Efface l'écran de la console
                Console.Clear();
                Console.WriteLine("=== PUISSANCE 4 ===\n");

                // Parcourt les 6 lignes du tableau
                for (int i = 0; i < 6; i++)
                {
                    // Parcourt les 7 colonnes du tableau
                    for (int j = 0; j < 7; j++)
                    {
                        // Si la case contient 0, elle est vide : on affiche un point
                        if (gameTab[i, j] == 0)
                            Console.Write("| . ");

                        // Si la case contient 1, on affiche le symbole X
                        else if (gameTab[i, j] == 1)
                            Console.Write("| X ");

                        // Sinon, on affiche le symbole O
                        else
                            Console.Write("| O ");
                    }

                    // Passe à la ligne suivante après avoir affiché une ligne complète
                    Console.WriteLine("|");
                }

                Console.WriteLine("-----------------------------");

                // Affiche les numéros des colonnes pour les joueurs
                Console.WriteLine("  1   2   3   4   5   6   7");
            }

   
            // La méthode retourne true si le jeton a été placé, false sinon
            static bool Jouer(int colonne, int joueur)
            {
                // Parcourt la colonne de bas en haut
                // On commence à la ligne 5 car c'est la dernière ligne du tableau
                for (int ligne = 5; ligne >= 0; ligne--)
                {
                    // Vérifie si la case est vide
                    if (gameTab[ligne, colonne] == 0)
                    {
                        // Place le jeton du joueur dans la case vide
                        gameTab[ligne, colonne] = joueur;

                        // Retourne true pour indiquer que le placement a réussi
                        return true;
                    }
                }

                // Si aucune case n'est vide, la colonne est pleine
                // On retourne false placement impossible
                return false;
            }

            // Méthode qui vérifie si un joueur a aligné 4 jetons
            // Elle retourne true si le joueur a gagné, sinon false
            static bool VerifierVictoire(int joueur)
            {
                // Vérification horizontale :
                // Recherche 4 jetons identiques sur une même ligne
                for (int i = 0; i < 6; i++)
                {
                    // On s'arrête à la colonne 3 pour ne pas dépasser les limites du tableau
                    for (int j = 0; j < 4; j++)
                    {
                        // Vérifie si les 4 cases côte à côte appartiennent au joueur
                        if (gameTab[i, j] == joueur &&
                            gameTab[i, j + 1] == joueur &&
                            gameTab[i, j + 2] == joueur &&
                            gameTab[i, j + 3] == joueur)

                            // Si les 4 jetons sont alignés, le joueur a gagné
                            return true;
                    }
                }

                // Vérification verticale :
                // Recherche 4 jetons identiques dans une même colonne
                for (int i = 0; i < 3; i++)
                {
                    // Parcourt les 7 colonnes
                    for (int j = 0; j < 7; j++)
                    {
                        // Vérifie les 4 cases situées les unes sous les autres
                        if (gameTab[i, j] == joueur &&
                            gameTab[i + 1, j] == joueur &&
                            gameTab[i + 2, j] == joueur &&
                            gameTab[i + 3, j] == joueur)

                            // Si les 4 jetons sont alignés verticalement, le joueur a gagné
                            return true;
                    }
                }

                // Vérification de la diagonale descendante :
                // Recherche 4 jetons alignés en diagonale vers le bas et la droite
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        // Vérifie les 4 cases en diagonale descendante
                        if (gameTab[i, j] == joueur &&
                            gameTab[i + 1, j + 1] == joueur &&
                            gameTab[i + 2, j + 2] == joueur &&
                            gameTab[i + 3, j + 3] == joueur)

                            // Si les 4 jetons sont alignés, le joueur a gagné
                            return true;
                    }
                }

                // Vérification de la diagonale montante :
                // Recherche 4 jetons alignés en diagonale vers le haut et la droite
                for (int i = 3; i < 6; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        // Vérifie les 4 cases en diagonale montante
                        if (gameTab[i, j] == joueur &&
                            gameTab[i - 1, j + 1] == joueur &&
                            gameTab[i - 2, j + 2] == joueur &&
                            gameTab[i - 3, j + 3] == joueur)

                            // Si les 4 jetons sont alignés, le joueur a gagné
                            return true;
                    }
                }

                // Si aucun alignement de 4 jetons n'a été trouvé,
                // le joueur n'a pas encore gagné
                return false;
            }

            static void Main(string[] args)
            {
                // Le joueur 1 commence la partie
                int joueur = 1;

                // Compteur qui permet de compter le nombre de coups joués
                int coups = 0;

                while (true)
                {
                    // Affiche la grille avant chaque tour
                    AfficherGrille();

                    // Affiche le numéro du joueur et son symbole (X ou O)
                    Console.WriteLine(
                        $"Joueur {joueur} ({(joueur == 1 ? "X" : "O")})");

                    // Demande au joueur de choisir une colonne entre 1 et 7
                    Console.Write("Choisissez une colonne (1 à 7) : ");

                    // TryParse vérifie si la saisie peut être convertie en nombre entier.
                    // La condition vérifie également que le nombre est compris entre 1 et 7.
                    if (!int.TryParse(Console.ReadLine(), out int colonne) ||
                        colonne < 1 || colonne > 7)
                    {
                        // Si la saisie est incorrecte, affiche un message d'erreur
                        Console.WriteLine("Colonne invalide !");

                        // Attend que le joueur appuie sur une touche
                        Console.ReadKey();

                        // Recommence la boucle sans changer de joueur
                        continue;
                    }

                    // Tente de placer le jeton dans la colonne choisie.
                    // On enlève 1 car les colonnes du tableau commencent à 0
                    if (!Jouer(colonne - 1, joueur))
                    {
                        // Si la colonne est pleine, affiche un message d'erreu
                        Console.WriteLine("Colonne pleine !");

                        // Attend que le joueur appuie sur une touche
                        Console.ReadKey();

                        // Recommence la boucle sans changer de joueur
                        continue;
                    }

                    // Ajoute 1 au compteur après chaque coup valide
                    coups++;

                    // Vérifie si le joueur vient de réaliser un alignement de 4 jetons
                    if (VerifierVictoire(joueur))
                    {
                        // Affiche la grille finale
                        AfficherGrille();

                        // Annonce le gagnant
                        Console.WriteLine($"Le joueur {joueur} a gagné !");

                        // Arrête la boucle et termine la partie
                        break;
                    }

                    // Vérifie si les 42 cases de la grille sont remplies
                    // sans qu'aucun joueur n'ait gagné
                    if (coups == 42)
                    {
                        //grille finale
                        AfficherGrille();

                        Console.WriteLine("Match nul !");

                        // Arrête la boucle
                        break;
                    }

                    // Change de joueur :
                    joueur = joueur == 1 ? 2 : 1;
                }

                Console.WriteLine("\nFin de la partie !");
                Console.ReadKey();
            }
        }
    }
}





