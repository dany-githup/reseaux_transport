using System;

namespace flotte;

public abstract class Vehicule
{
    // Attributs privés
    private int numero;
    private int vitesse;        // en km/h
    private int capaciteMax;
    private Moteur moteur;

    // Propriété Numero : lecture seule
    public int Numero
    {
        get { return numero; }
    }

    // Propriété Vitesse : lecture publique, écriture privée avec contrôle
    public int Vitesse
    {
        get { return vitesse; }
        private set
        {
            if (value < 0 || value > 120)
            {
                throw new ArgumentOutOfRangeException(nameof(Vitesse),
                    "La vitesse doit être comprise entre 0 et 120 km/h.");
            }
            vitesse = value;
        }
    }

    // Propriété pour la capacité (lecture seule, utile pour affichage)
    public int CapaciteMax
    {
        get { return capaciteMax; }
    }

    // Accès protégé au moteur pour les classes dérivées
    protected Moteur Moteur
    {
        get { return moteur; }
    }

    // Constructeur
    public Vehicule(int numero, int capaciteMax, int puissanceMoteur)
    {
        this.numero = numero;
        this.capaciteMax = capaciteMax;
        this.moteur = new Moteur(puissanceMoteur);
        this.vitesse = 0;
    }

    // Méthodes de comportement
    public void Accelerer(int increment)
    {
        int nouvelleVitesse = Vitesse + increment;
        if (nouvelleVitesse > 120)
        {
            nouvelleVitesse = 120;
        }
        Vitesse = nouvelleVitesse;
    }

    public void Freiner(int decrement)
    {
        int nouvelleVitesse = Vitesse - decrement;
        if (nouvelleVitesse < 0)
        {
            nouvelleVitesse = 0;
        }
        Vitesse = nouvelleVitesse;
    }

    // Méthodes abstraites
    public abstract void Demarrer();
    public abstract string GetTypeVehicule();

    // AfficherEtat()
    public void AfficherEtat()
    {
        Console.WriteLine($"Véhicule n°{Numero} ({GetTypeVehicule()}) - Vitesse : {Vitesse} km/h - Moteur allumé : {Moteur.EstAllume()}");
    }
}               