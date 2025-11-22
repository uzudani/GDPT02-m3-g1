using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Proiettile
//Questa classe definisce un MODELLO GENERICO per tutti i "proiettili"
//che hanno proprieta' comuni
{
    [SerializeField] protected float speed;
    [SerializeField] protected float range;
    //Tutti i proiettili avranno una velocita' speed ed una gittata range
    //Con "protected" le mie variabili sono accessibili alle "classi figlie"
    //ma non da altri script.

    public Proiettile(float speed, float range)
    //Il costruttore riceve questi valori e li assegna
    {
        this.speed = speed;
        this.range = range;
    }

    public virtual void Lancia() { }
    //Il metodo Lancia e' VIRTUALE, vuol dire che QUI NON FA NULLA
    //ma puo essere SOVRASCRITTO nelle classi "figlie"
}
