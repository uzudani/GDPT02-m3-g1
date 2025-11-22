using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PallaMagica : Proiettile
//Anche qui ereditiamo da "Proiettile"
{
    [SerializeField] private int maxRimbalzi;

    public PallaMagica(float speed, float range, int maxRimbalzi) : base(speed, range)
    {
        this.maxRimbalzi = maxRimbalzi;
    }

    public override void Lancia()
    //Genera un numero casuale di rimbalzi e lo stampa
    {
        int rimbalzi = Random.Range(0, maxRimbalzi + 1);
        if (rimbalzi <= 0)
        {
            Debug.Log("La palla magica non ha rimbalzato !!");
        }
        else
        {
            Debug.Log($"La palla magica ha rimbalzato {rimbalzi} volte a velocita' {speed} con gittata {range} !");
        }      
    }
}
