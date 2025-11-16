using Unity.VisualScripting;
using UnityEngine;

public class Character
{
    private string _name;
    private int _hp;

    //Constructor
    public Character(string name, int hp)
    {
        SetName(name);
        SetHp(hp);
    }
    //Functionality
    public void TakeDamage(int damage)
    {
        _hp = Mathf.Max(0, _hp - damage);
    }
    public virtual void Attack(Character target)
    {
        TakeDamage(1);
    }
    //Getter
    public string GetName() => _name;
    public int GetHp() => _hp;

    //Setter
    public void SetName(string name)
    {
        if (!name.IsUnityNull())
        { _name = name; }
    }

    public void SetHp(int hp)
    { _hp = Mathf.Max(0, hp); }
}
