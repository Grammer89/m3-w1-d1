using UnityEngine;

public class Warrior : Character
{
    //Constructor
    public Warrior(string name, int hp) : base(name, hp)
    {

    }
    //Functionality
    public override void Attack(Character target)
    {
        target.TakeDamage(10);
        Debug.Log("Il guerriero " + GetName() + " colpisce con la spada");
        Debug.Log("Infligge " + (10) + " danni");
        Debug.Log("Il nemico" + target.GetName() + " ha ancora " + target.GetHp() + " HP rimanenti");
    }

}
