using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lanciatore : MonoBehaviour
//Questo script essendo MonoBehaviour puo essere assegnato ad un GameObject
{
    void Start()
    {
        {
            List<Proiettile> proiettili = new List<Proiettile>();
            //Creo una lista di proiettili che in questo caso contiene Freccia e PallaMagica

            //I proiettili vengono creati con "new" usando costruttori personalizzati
            Freccia freccia = new Freccia(60f, 120f, 4);
            PallaMagica palla = new PallaMagica(40f, 90f, 6);

            //AGGIUNGO "add" gli oggetti freccia e palla, creati poco fa con relativi costruttori,
            //alla lista proiettili
            proiettili.Add(freccia);
            proiettili.Add(palla);

            foreach (Proiettile p in proiettili)
            //Scorro nella lista proiettili ed esegui Lancia() ad ogni proiettile "p"
            {
                p.Lancia();
            }
        }
    }
}
