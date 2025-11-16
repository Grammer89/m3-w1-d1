using UnityEngine;

public class Freccia : Proiettile
{
    private int _NumeroFrecceSimultanee;

    public override void Lancia()
    {
        Debug.Log(" Numero Frecce Simultanee: " + _NumeroFrecceSimultanee);
        Debug.Log("Gittata " + getGittata());
        Debug.Log("Velocita " + getVelocita());

    }


    public Freccia(int Frecce, float Velocita, float Gittata) : base(Velocita, Gittata)
    {
        SetNumeroFrecce(Frecce);
    }
    public int GetNumeroFrecce() => _NumeroFrecceSimultanee;
    public void SetNumeroFrecce(int frecce)
    {
        _NumeroFrecceSimultanee = Mathf.Max(0, frecce);

    }

}
