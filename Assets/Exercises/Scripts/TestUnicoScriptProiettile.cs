using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestUnicoScriptProiettile
    : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float range;

    public virtual void Lancia() { }

    public class Lanciatore : MonoBehaviour
    {
        void Start()
        {
            List<TestUnicoScriptProiettile> proiettili = new List<TestUnicoScriptProiettile>();

            Freccia freccia = new Freccia
            {
                speed = 60f,
                range = 120f,
                NumeroFrecceSimultanee = 4
            };

            PallaMagica palla = new PallaMagica
            {
                speed = 40f,
                range = 90f,
                MaxRimbalzi = 6
            };

            proiettili.Add(freccia);
            proiettili.Add(palla);

            foreach (TestUnicoScriptProiettile p in proiettili)
            {
                p.Lancia();
            }
        }
    }

    public class Freccia : TestUnicoScriptProiettile
    {
        public int NumeroFrecceSimultanee;
        public override void Lancia()
        {
            Debug.Log($"Freccie scoccate: {NumeroFrecceSimultanee} a velocita' {speed} con gittata {range} !");
        }
    }
    public class PallaMagica : TestUnicoScriptProiettile
    {
        public int MaxRimbalzi;
        public override void Lancia()
        {
            int rimbalzi = Random.Range(0, MaxRimbalzi + 1);
            Debug.Log($"La palla magica ha rimbalzato {MaxRimbalzi} volte a velocita' {speed} con gittata {range} !");
        }
    }
}
