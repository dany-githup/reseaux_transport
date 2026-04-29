using System;

namespace flotte;

public class Moteur
{
    // Attributs privés
    private int puissance;
    private bool allume;

    // Attribut statique
    private static int puissanceMax = 500;

    // Constructeur : reçoit la puissance, allume initialisé à false
    public Moteur(int puissance)
    {
        this.puissance = puissance;
        this.allume = false;
    }

    // Méthodes d'instance
    public void Demarrer()
    {
        allume = true;
    }

    public void Arreter()
    {
        allume = false;
    }

    public bool EstAllume()
    {
        return allume;
    }

    public int GetPuissance()
    {
        return puissance;
    }

    // Méthode statique
    public static int GetPuissanceMax()
    {
        return puissanceMax;
    }

    // Propriété en lecture seule
    public int Puissance
    {
        get { return puissance; }
    }

}
