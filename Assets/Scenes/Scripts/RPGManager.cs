using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RPGManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        List<Character> listaArena = new List<Character>();
        Warrior Pdor = new Warrior("Pdor", 25);
        Mage Tafazzi = new Mage("Tafazzi", 10);
        Archer Ajeje = new Archer("Ajeje", 20);

        listaArena.Add(Pdor);
        listaArena.Add(Tafazzi);
        listaArena.Add(Ajeje);
        foreach (Character attacker in listaArena)
        {
            foreach (Character defender in listaArena)
            {
                if (attacker == defender)
                { continue; }
                attacker.Attack(defender);
                Debug.Log(" Attacco speciale di " + attacker.GetName());
                attacker.TakeDamage(Random.Range(0, 21));
            }
        }

    }

}
