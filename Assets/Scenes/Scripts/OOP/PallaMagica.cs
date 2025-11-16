using UnityEngine;

public class PallaMagica : Proiettile
{
    private int _MaxRimbalzi;

    //Constructor
    public PallaMagica(int rimbalzi, float velocita, float gittata) : base(velocita, gittata)
    {
        SetRimbalzi(rimbalzi);
    }

    //Function

    public override void Lancia()
    {

        Debug.Log(" Numero Rimbalzi Palla Magica: " + _MaxRimbalzi);
        Debug.Log("Gittata " + getGittata());
        Debug.Log("Velocita " + getVelocita());
    }


    //Getter & Setter
    public int GetRimbalzi() => _MaxRimbalzi;
    public void SetRimbalzi(int rimbalzi)
    {
        _MaxRimbalzi = Random.Range(0, rimbalzi + 1);
    }
}
