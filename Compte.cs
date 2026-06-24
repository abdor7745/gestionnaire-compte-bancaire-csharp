using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Collections.Generic;

namespace P3C8
{
   abstract class Compte
    {
        private int solde;

        string chemin = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
    "Banque.txt"
);

        List<string> infos = new List<string> { };

         public int Solde
        {
            get { return solde; }
            set { solde = value; }
        }
        public Compte()
        {
            
            if (!File.Exists(chemin))
            {
                File.WriteAllLines(chemin, infos);
            }
        }

        public void Sauvegarder()
        {
            File.AppendAllLines(chemin, infos);
        }

        public abstract void AfficherSolde();
        protected abstract string TypeCompte();
        public int Depot()
        {
            Console.WriteLine("Quel montant souhaitez-vous déposer ? ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out int depot))
            {
                Console.WriteLine("Montant invalide.");
                return 0;
            }
            solde = solde + depot;
            string message = $"{TypeCompte()} - Dépôt: {depot} € le {DateTime.Now.ToString("dd/MM/yyyy à HH:mm:ss")}";
            infos.Add(message);
            File.AppendAllText(chemin, message + Environment.NewLine);
            Console.WriteLine($"Vous avez déposé : {depot} €");
            return depot;
        }

        public int Retrait()
        {
            Console.WriteLine("Quel montant souhaitez-vous rétirer ? ");
            string input = Console.ReadLine();
            if (!int.TryParse(input, out int retrait))
            {
                Console.WriteLine("Montant invalide.");
                return -1;
            }
            if (retrait <= solde)
            {
                solde = solde - retrait;
                string message = $"{TypeCompte()} - Retrait: {retrait} € le {DateTime.Now.ToString("dd/MM/yyyy à HH:mm:ss")}";
                infos.Add(message);
                File.AppendAllText(chemin, message + Environment.NewLine);
                Console.WriteLine($"Vous avez rétiré : {retrait} € !");
                return retrait;
            }
            else
            {
                Console.WriteLine("Solde Insuffisant !");
                return -1;

            }

        }
    }

        class CompteEpargne : Compte
        {
        public override void AfficherSolde()
        {
            Console.WriteLine("Solde du compte épargne: " + Solde);
        }

        protected override string TypeCompte()
        {
            return "Compte épargne";
        }

    }

        class CompteCourant : Compte
        {
        public override void AfficherSolde()
        {
            Console.WriteLine("Solde du compte courant: " + Solde);
        }

        protected override string TypeCompte()
        {
            return "Compte courant";
        }
    }
    
}
