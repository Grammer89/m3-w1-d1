
using UnityEngine;

public class Proiettile
{
    private float _velocita;
    private float _gittata;

    public virtual void Lancia()
    {

    }

    public virtual void Lancia(float Velocita, float Gittata)
    {
        Debug.Log("Velocità: " + this._velocita);
        Debug.Log("Gittata: " + this._gittata);
    }

    public Proiettile(float Velocita, float Gittata)
    {
        SetVelocita(Velocita);
        SetGittata(Gittata);
    }
    public float getVelocita() => _velocita;
    public float getGittata() => _gittata;

    public void SetVelocita(float Velocita)
    {
        if (Velocita < 0)
        { _velocita = 0; }
        else
        { _velocita = Velocita; }
    }

    public void SetGittata(float Gittata)
    {
        { _gittata = Gittata; }
    }
}
