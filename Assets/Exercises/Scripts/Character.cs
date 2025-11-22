using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character
{
    public string nome;
    public int vita;

    public Character(string nome, int vita)
    //Inizializzo nome e vita per distinguere campo interno dal parametro
    {
        this.nome = nome;
        this.vita = vita;
    }

    public virtual void Attack(Character target)
    //Virtuale per essere sovrascritto alle classi "figlie", genera 1 Danno seguendo la consegna
    {
        target.TakeDamage(1);
    }

    public void TakeDamage(int danno)
    //Metodo per ridurre vita e stampare il danno
    {
        vita -= danno;
        Debug.Log($"{nome} ha subito {danno} danno. Vita totale: {vita}");
    }

    //COMMENTO FIN QUI: Ogni personaggio puo attaccare e subire danni: ho scritto il comportamento base!

    //ADESSO genero le classi che lavoreranno con questo metodo.

    public class Warrior : Character
    {
        public Warrior(string nome, int vita) : base(nome, vita) { }
        //Passo i parametri al costruttore della classe "madre"
        public override void Attack(Character target)
        //Sovrascrivo Attack per infliggere 10 di danno
        {
            target.TakeDamage(10);
            Debug.Log($"{nome} colpisce con la spada! Vita del bersaglio: {target.vita}");
        }
    }
    public class Mage : Character
    {
        public Mage(string nome, int vita) : base(nome, vita) { }

        public void CastSpell(Character target)
        //Metodo specifico per questa classe, pertanto non un override
        {
            target.TakeDamage(12);
            Debug.Log($"{nome} lancia una magia! Vita del bersaglio: {target.vita}");
        }
    }
    public class Archer : Character
    {
        public Archer(string nome, int vita) : base(nome, vita) { }

        public void Multishot(List<Character> nemici)
        {
            foreach (Character nemico in nemici)
            {
                nemico.TakeDamage(7);
                Debug.Log($"{nome} colpisce {nemico.nome} con una freccia! Vita rimanente: {nemico.vita}");
                nemico.TakeDamage(7);
                Debug.Log($"{nome} colpisce {nemico.nome} con una seconda freccia! Vita rimanente: {nemico.vita}");
            }
        }
    }
}
