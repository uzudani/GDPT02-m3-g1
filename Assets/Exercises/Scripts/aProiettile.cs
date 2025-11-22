using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class aProiettile // Dichiaro la classe astratta
{
    public float Speed; //Ogni proiettile avra' una velocita'

    public aProiettile(float speed) //Costruttore che impone una velocita' ad ogni proiettile creato
    {
        Speed = speed;
    }

    public abstract void Lancia(); //Preparo per le sottoclassi la condizione che "devono essere lanciati"
}

//Ereditarieta' "aProiettile" 
public class aFreccia : aProiettile
{
    public aFreccia(float speed) : base(speed) { } // : base(speed) passa il parametro al costruttore inizializzando speed

    public override void Lancia() // Implementazione del metodo astratto
    {
        Debug.Log($"Freccia lanciata a velocità {Speed} !");
    }
}

public class aPallaMagica : aProiettile
{
    public aPallaMagica(float speed) : base(speed) { }

    public override void Lancia()
    {
        Debug.Log($"Palla Magica lanciata a velocità {Speed} !");
    }
}
