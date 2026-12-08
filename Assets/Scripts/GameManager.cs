using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] public int nbr_batterie = 0;
    [SerializeField] public int max_batterie = 3;
    [SerializeField] private TextMeshProUGUI ui_batterie;
    [SerializeField] public float hp_joueur = 100.0f;


    public static GameManager instance;


    void Start()
    {
        if (instance == null) instance = this;
        ui_batterie.text = nbr_batterie + "/" + max_batterie;
    }

    void Update()
    {

    }

    public void CollectBatterie()
    {
        nbr_batterie++;
        ui_batterie.text = nbr_batterie + "/" + max_batterie;
    }

    public void BatterieInstaller()
    {
        nbr_batterie--;
        ui_batterie.text = nbr_batterie + "/" + max_batterie;
    }

    public void PlayerTakesDamage() 
    {
        hp_joueur -= 25;
    }
}
