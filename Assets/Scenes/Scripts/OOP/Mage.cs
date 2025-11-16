using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mage : Character
{


    //Constructor
    public Mage(string name, int hp) : base(name, hp)
    {

    }
    //Functionality
    public override void Attack(Character target)
    {


        target.TakeDamage(12);
        Debug.Log("Il mago " + GetName() + " lancia una magia");
        Debug.Log("Infligge " + (12) + " danni");
        Debug.Log("Il nemico" + target.GetName() + " ha ancora " + target.GetHp() + " HP rimanenti");

    }

}
