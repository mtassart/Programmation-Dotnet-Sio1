namespace quetefonction
{
    internal class Program
    {
        // Exercice 1 : Calcule les XP nécessaires pour atteindre un niveau
        static int ExperienceRequise(int niveau)
        {
            return 20 * niveau * niveau + 30 * niveau + 50;
        }

        // Exercice 2 : Retourne le tag du joueur
        static string TagJoueur(string pseudo, string classe, string serveur)
        {
            string tag = pseudo + "." + classe + "@" + serveur;
            return tag;
        }

        // Exercice 3 : Retourne le blason du joueur
        static string BlasonJoueur(string pseudo, string nom)
        {
            string blason = "[" + pseudo[0] + "." + nom[0] + "]";
            return blason;
        }

        // Exercice 4 : Affiche la fiche complète du joueur
        static void AfficherFiche(string pseudo, string classe, string serveur, int niveau)
        {
            Console.WriteLine("==============================");
            Console.WriteLine(" " + TagJoueur(pseudo, classe, serveur));
            Console.WriteLine("  Niveau : " + niveau);
            Console.WriteLine("  XP pour le niveau suivant : " + ExperienceRequise(niveau));
            Console.WriteLine("==============================");
        }

        // Exercice 5 : Retourne la valeur absolue d'un nombre
        static int Absolu(int n)
        {
            if (n < 0)
            {
                return -n;
            }
            else
            {
                return n;
            }
        }

        // Exercice 6 : Calcule la distance entre le héros et le monstre
        static int Distance(int posHeros, int posMonstre)
        {
            return Absolu(posHeros - posMonstre);
        }

        // Défi 9 : Retourne le rang du héros
        static string RangDuHeros(int niveau)
        {
            if (niveau < 4)
            {
                return "Novice";
            }
            else if (niveau < 9)
            {
                return "Aguerri";
            }
            else if (niveau < 19)
            {
                return "Héros";
            }
            else
            {
                return "Légende";
            }
        }
        // Retourne le plus grand élément du tableau
        static decimal ButinMax(decimal[] tab)
        {
            int i;
            decimal max = tab[0];
            for (i = 1; i < tab.Length; i++)
            {
                if (tab[i] > max) max = tab[i];
            }
            return max;
        }

        // Retourne le plus petit élément du tableau
        static decimal ButinMin(decimal[] tab)
        {
            int i;
            decimal min = tab[0];
            for (i = 1; i < tab.Length; i++)
            {
                if (tab[i] < min) min = tab[i];
            }
            return min;
        }

        // Retourne la moyenne des éléments du tableau
        static decimal MoyenneButin(decimal[] tab)
        {
            int i;
            decimal cumul = 0m;
            for (i = 0; i < tab.Length; i++)
            {
                cumul = cumul + tab[i];
            }
            return cumul / tab.Length;
        }

        static int PvApresSoin(int pv, int soin, int pvMax)
        {
            int nouveauxPv = pv + soin;
            if (nouveauxPv > pvMax) return pvMax;
            else return nouveauxPv;
        }

        // Programme principal
        static void Main(string[] args)
        {
            // Exercice 1 : Calcul de l'expérience
            Console.Write("Entrez un niveau : ");
            int niveau = int.Parse(Console.ReadLine());

            int xp = ExperienceRequise(niveau);

            Console.WriteLine("Pour atteindre le niveau " + niveau + ", il faut " + xp + " XP.");

            Console.WriteLine();

            // Exercice 2 : Création du tag joueur
            Console.Write("Pseudo : ");
            string pseudo = Console.ReadLine();

            Console.Write("Classe (guerrier, mage, voleur...) : ");
            string classe = Console.ReadLine();

            Console.Write("Serveur : ");
            string serveur = Console.ReadLine();

            Console.WriteLine("Votre tag est {0}", TagJoueur(pseudo, classe, serveur));

            Console.WriteLine();

            // Exercice 3 : Création du blason joueur
            Console.Write("Nom : ");
            string nom = Console.ReadLine();

            Console.WriteLine("Votre blason est {0}", BlasonJoueur(pseudo, nom));

            Console.WriteLine();

            // Exercice 4 : Affichage de la fiche joueur
            AfficherFiche(pseudo, classe, serveur, niveau);

            Console.WriteLine();

            // Exercice 5 et 6 : Calcul de la distance
            Console.Write("Position du héros : ");
            int posHeros = int.Parse(Console.ReadLine());

            Console.Write("Position du monstre : ");
            int posMonstre = int.Parse(Console.ReadLine());

            int distance = Distance(posHeros, posMonstre);

            Console.WriteLine("Le monstre est à " + distance + " case(s).");

            Console.WriteLine();

            // Défi 9 : Affichage du rang du héros
            Console.WriteLine("Rang : " + RangDuHeros(niveau));
            // EX1 : Défi 10 : Calcul du butin coffre
            decimal[] butin = { 10.50m, 12m, 16.25m, 8m, 14m, 18.75m };
            Console.WriteLine("Plus gros butin : {0} couronnes", ButinMax(butin));
            Console.WriteLine("Plus petit butin : {0} couronnes", ButinMin(butin));
            Console.WriteLine("Butin moyen : {0} couronnes", MoyenneButin(butin));

            // Défi 11 : Affichage des PV après soin
            int pvHeros = 40;
            int i;
            for (i = 1; i <= 3; i++)
            {
                pvHeros = PvApresSoin(pvHeros, 30, 100);
                Console.WriteLine("Après la potion {0} : {1} PV", i, pvHeros);
            }
        }
    }
}
