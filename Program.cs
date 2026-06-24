using System;
using P3C8;

// See https://aka.ms/new-console-template for more information
class Program
{
    
    public static void Main(string[] args)
    {
        Client client = new Client();
        client.nom = "Ibrahim";
        client.numeroDeCompte = 009999888877655432;

        CompteCourant compteCourant = new CompteCourant();
        CompteEpargne compteEpargne = new CompteEpargne();
        
        string choix = "";
        while (choix != "X")
        {
            Console.WriteLine("Appuyez sur Entrée pour afficher le menu.");
            Console.ReadLine();
            Console.WriteLine(@"Veuillez sélectionner une option ci-dessous :
[I] Voir les informations sur le titulaire du compte
[CS] Compte courant - Consulter le solde
[CD] Compte courant - Déposer des fonds
[CR] Compte courant - Retirer des fonds
[ES] Compte épargne - Consulter le solde
[ED] Compte épargne - Déposer des fonds
[ER] Compte épargne - Retirer des fonds
[X] Quitter");
            choix = Console.ReadLine().ToUpper();
            switch(choix)
            {
                case "I": Console.WriteLine("---------Vos informations--------- ");
                    Console.WriteLine("Nom\t\tNuméro de compte");
                    Console.WriteLine($"{ client.nom}\t\t{client.numeroDeCompte}");
                    break;
                case "CS": compteCourant.AfficherSolde();
                    break;
                case "CD": compteCourant.Depot();
                    break;
                case "CR": compteCourant.Retrait();
                    break;
                case "ES": compteEpargne.AfficherSolde();
                    break;
                case "ED": compteEpargne.Depot();
                    break;
                case "ER": compteEpargne.Retrait();
                    break;
                default: 
                    if(choix != "X")
                        Console.WriteLine("Entrée invalide !");
                    break;
            }
        }
        
       
    }

}
