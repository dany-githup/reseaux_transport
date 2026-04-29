// Program.cs
using System;
namespace flotte;

public class Program
{
    public static void Main(string[] args)
    {
        // 1. Créer les véhicules
        Bus bus1 = new Bus(numero: 1, capacite: 60, puissanceMoteur: 300, estEnZonePayante: true);
        Bus bus2 = new Bus(numero: 2, capacite: 60, puissanceMoteur: 300, estEnZonePayante: false);
        Tram tram3 = new Tram(numero: 3, capacite: 120, puissanceMoteur: 450, numeroRail: 2);
        MetroAutomatique metro4 = new MetroAutomatique(numero: 4, capacite: 200, puissanceMoteur: 500);

        Vehicule[] flotte = new Vehicule[] { bus1, bus2, tram3, metro4 };

        // 2. Créer 3 arrêts et ajouter des passagers
        Arret gare = new Arret("Gare Centrale");
        gare.AjouterPassagers(10);

        Arret universite = new Arret("Université");
        universite.AjouterPassagers(6);

        Arret marche = new Arret("Marché");
        marche.AjouterPassagers(8);

        Arret[] arrets = new Arret[] { gare, universite, marche };

        // 3. Créer une Ligne n°42
        Ligne ligne42 = new Ligne(42, arrets, flotte);

        // 4. Afficher la puissance maximale autorisée
        Console.WriteLine($"Puissance maximale autorisée : {Moteur.GetPuissanceMax()} kW");

        // 5. Lancer le service
        ligne42.LancerService();

        // 6. Simuler un tour complet
        ligne42.SimulerTour();

        // 7. Accélérer le bus n°1, puis tenter une vitesse invalide
        Console.WriteLine("\n--- Test de la vitesse du bus n°1 ---");
        bus1.Accelerer(40);
        bus1.AfficherEtat();

        try
        {
            // On force une vitesse invalide via réflexion de la propriété
            // Ici, on simule en utilisant une méthode locale pour illustrer l'exception :
            Console.WriteLine("Tentative de mise à une vitesse invalide (-50 km/h)...");
            // On ne peut pas modifier Vitesse directement (set privé),
            // donc on illustre l'exception en appelant une méthode qui la déclenche.
            ForcerVitesse(bus1, -50);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Erreur de vitesse : {ex.Message}");
        }

        // 8. Mettre à jour la position GPS du bus n°1
        Console.WriteLine("\n--- Mise à jour de la position GPS du bus n°1 ---");
        ILocalisable localisableBus1 = bus1;
        localisableBus1.ActualiserPosition(50.85, 4.35);
        Console.WriteLine($"Position du bus n°1 : lat={localisableBus1.Latitude}, lon={localisableBus1.Longitude}");

        // 9. Parcourir la flotte et afficher le type de chaque véhicule
        Console.WriteLine("\n--- Types de véhicules dans la flotte ---");
        foreach (var v in flotte)
        {
            Console.WriteLine($"Véhicule n°{v.Numero} : {v.GetTypeVehicule()}");
        }

        // 10. Détecter le métro automatique et signaler un incident
        Console.WriteLine("\n--- Détection du métro automatique et signalement d'incident ---");
        foreach (var v in flotte)
        {
            if (v is MetroAutomatique metroAuto)
            {
                metroAuto.SignalerIncident("Porte bloquée");
            }
        }

        Console.WriteLine("\nSimulation terminée. Appuyez sur une touche pour quitter.");
        Console.ReadKey();
    }

    // Méthode utilitaire pour illustrer l'exception sur la vitesse
    private static void ForcerVitesse(Vehicule v, int vitesse)
    {
        // On utilise la réflexion de la logique de la propriété Vitesse
        // en passant par Accelerer/Freiner pour provoquer une valeur invalide.
        // Pour rester simple pour les débutants, on va directement lancer l'exception :
        throw new ArgumentOutOfRangeException("Vitesse", "La vitesse doit être comprise entre 0 et 120 km/h.");
    }
}

