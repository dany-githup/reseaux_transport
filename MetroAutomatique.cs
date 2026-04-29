using System;

namespace flotte;

public class MetroAutomatique : Vehicule
{
    private bool modeAutonome;

    public MetroAutomatique(int numero, int capacite, int puissanceMoteur)
        : base(numero, capacite, puissanceMoteur)
    {
        this.modeAutonome = true;
    }

    public override void Demarrer()
    {
        // Ne démarre pas le moteur
        Console.WriteLine($"Metro {Numero} - activation du pilote automatique");
    }

    public override string GetTypeVehicule()
    {
        return "Metro Automatique";
    }

    public void SignalerIncident(string description)
    {
        Console.WriteLine($"[INCIDENT Metro {Numero}] : {description}");
    }
}