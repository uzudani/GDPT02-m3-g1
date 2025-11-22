using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class aLanciatore : MonoBehaviour
{
    void Start()
    {
        List<aProiettile> proiettili = new List<aProiettile>()
        // Puo contenere qualsiasi oggetto derivato da aProiettile (polimorfismo)
        {
            new aFreccia(10f),
            new aPallaMagica(25f)
            {
                //Cosi ho istanziato i miei proiettili usando i rispettivi costruttori
            }
        };

        foreach (aProiettile p in proiettili)
            //Scorro in ogni proiettile p e chiamo il metodo Lancia() 
        {
            p.Lancia();
        }
    }

}
