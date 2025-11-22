using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Freccia : Proiettile
//Questa classe deriva da "Proiettile", quindi EREDITA speed, range e Lancia()
{
    [SerializeField] private int numeroFrecceSimultanee;

    public Freccia(float speed, float range, int numeroFrecceSimultanee) : base(speed, range)
    //Il costruttore riceve anche numeroFrecceSimultanee e lo assegna
    {
        this.numeroFrecceSimultanee = numeroFrecceSimultanee;
    }

    public override void Lancia()
    {
        Debug.Log($"Frecce scoccate: {numeroFrecceSimultanee} a velocita' {speed} con gittata {range} !");
    }
}
