using System;
using Gamix.Backend;

namespace Gamix.Backend
{
    class Program
    {
        static void Main(string[] args)
        {
            var server = new GameServerManager();
            bool running = true;

            Console.WriteLine("========================================");
            Console.WriteLine("   GAMIX BACKEND - SIMULATEUR DE JEU    ");
            Console.WriteLine("========================================");

            // Création de quelques joueurs par défaut pour le test immédiat
            var p1 = server.RegisterPlayer("CyberGamer");
            var p2 = server.RegisterPlayer("PixelQueen");
            server.SubmitScore(p1.Id, 2500);
            server.SubmitScore(p2.Id, 4200);

            while (running)
            {
                Console.WriteLine("\n--- MENU PRINCIPAL ---");
                Console.WriteLine("1. Afficher le Leaderboard");
                Console.WriteLine("2. Enregistrer un nouveau joueur");
                Console.WriteLine("3. Simuler un score pour un joueur");
                Console.WriteLine("4. Quitter");
                Console.Write("Votre choix (1-4) : ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n--- CLASSEMENT ACTUEL (LEADERBOARD) ---");
                        int rank = 1;
                        foreach (var entry in server.GetTopScores())
                        {
                            Console.WriteLine($"{rank}. {entry.Username} — {entry.Score} pts");
                            rank++;
                        }
                        break;

                    case "2":
                        Console.Write("Entrez le pseudo du joueur : ");
                        string? pseudo = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(pseudo))
                        {
                            var newP = server.RegisterPlayer(pseudo);
                            Console.WriteLine($"[Succès] Joueur {newP.Username} créé avec l'ID {newP.Id}");
                        }
                        break;

                    case "3":
                        Console.Write("Entrez le pseudo du joueur (ex: CyberGamer) : ");
                        string? target = Console.ReadLine();
                        Console.Write("Entrez le score à soumettre : ");
                        if (int.TryParse(Console.ReadLine(), out int score))
                        {
                            Console.WriteLine($"[Succès] Score de {score} enregistré pour {target} !");
                        }
                        else
                        {
                            Console.WriteLine("[Erreur] Score invalide.");
                        }
                        break;

                    case "4":
                        running = false;
                        Console.WriteLine("Fermeture du serveur Gamix...");
                        break;

                    default:
                        Console.WriteLine("[Erreur] Choix invalide.");
                        break;
                }
            }
        }
    }
}
