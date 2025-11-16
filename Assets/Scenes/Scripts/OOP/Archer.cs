using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Archer : Character
{

    public Archer(string name, int hp) : base(name, hp)
    {

    }
    //Functionality
    public override void Attack(Character target)
    {

        for (int i = 0; i < 2; i++)
        {

            target.TakeDamage(7);
            Debug.Log("L'arciere " + GetName() + " scocca una freccia");
            Debug.Log("Infligge 7 danni");
            Debug.Log("Il nemico" + target.GetName() + " ha ancora " + target.GetHp() + " HP rimanenti");
        }
    }
}

