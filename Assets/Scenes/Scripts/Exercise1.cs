using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise1 : MonoBehaviour
{
    private void Start()
    {
        Freccia FrecciaAppuntita = new Freccia(10, 5, 20);
        PallaMagica FireBall = new PallaMagica(0, 500, 1000);

        FrecciaAppuntita.Lancia();
        FireBall.Lancia();
    }



}
