using System;

namespace flotte;

public class Bus : Vehicule, ILocalisable
{
    private bool estEnZonePayante;

    // Attributs pour la localisation
    private double latitude;
    private double longitude;

    // Propriétés de l'interface ILocalisable
    public double Latitude => latitude;
    public double Longitude => longitude;

    // Constructeur
    public Bus(int numero, int capacite, int puissanceMoteur, bool estEnZonePayante)
        : base(numero, capacite, puissanceMoteur)
    {
        this.estEnZonePayante = estEnZonePayante;
        this.latitude = 0;
        this.longitude = 0;
    }

    // Implémentation de Demarrer()
    public override void Demarrer()
    {
        Moteur.Demarrer();
        string zone = estEnZonePayante ? "payante" : "gratuite";
        Console.WriteLine($"Bus {Numero} prêt - zone {zone}");
    }

    // Type de véhicule
    public override string GetTypeVehicule()
    {
        return "Bus";
    }

    // Implémentation de l'interface ILocalisable
    public void ActualiserPosition(double lat, double lon)
    {
        latitude = lat;
        longitude = lon;
    }
}