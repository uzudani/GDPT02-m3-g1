using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Character;

public class RPGManager : MonoBehaviour
{
    void Start()
    {
        //Creazione della lista di personaggi
        List<Character> party = new List<Character>();

        //Aggiunta di almeno un personaggio per tipo
        Warrior guerriero = new Warrior("Jimmy", 100);
        Mage mago = new Mage("Fabio", 80);
        Archer arciere = new Archer("Daniele", 90);

        party.Add(guerriero);
        party.Add(mago);
        party.Add(arciere);

        //Iterazione sui personaggi
        foreach (Character c in party)
        {
            //Prima dell'attacco
            Debug.Log($"{c.nome} ha {c.vita} punti vita.");

            //Danno casuale
            int dannoCasuale = Random.Range(1, 21);
            c.TakeDamage(dannoCasuale);

            //Dopo il danno
            Debug.Log($"Adesso {c.nome} ha {c.vita} punti vita.");
        }
    }
}
