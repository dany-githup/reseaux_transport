using System;

namespace flotte;

public class Ligne
{
    private int numeroLigne;
    private Arret[] arrets;
    private Vehicule[] vehicules;

    public Ligne(int numeroLigne, Arret[] arrets, Vehicule[] vehicules)
    {
        this.numeroLigne = numeroLigne;
        this.arrets = arrets;
        this.vehicules = vehicules;
    }

    public void LancerService()
    {
        Console.WriteLine($"--- Lancement du service de la ligne {numeroLigne} ---");
        foreach (var v in vehicules)
        {
            v.Demarrer(); // appel polymorphique
        }
    }

    public void SimulerTour()
    {
        Console.WriteLine($"--- Simulation d'un tour complet de la ligne {numeroLigne} ---");

        foreach (var v in vehicules)
        {
            foreach (var a in arrets)
            {
                Console.WriteLine($"\nLe véhicule n°{v.Numero} ({v.GetTypeVehicule()}) arrive à l'arrêt {a.Nom}");

                int montes = a.FaireMonter(5);
                Console.WriteLine($"{montes} passagers montent. Il reste {a.GetPassagersEnAttente()} en attente.");

                v.AfficherEtat();
            }
        }
    }
}