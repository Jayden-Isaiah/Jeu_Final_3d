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
        ui_batterie.text = "Batterie : " + nbr_batterie + "/" + max_batterie;
    }

    void Update()
    {

    }

    public void CollectBatterie()
    {
        nbr_batterie++;
        ui_batterie.text = "Batterie : " + nbr_batterie + "/" + max_batterie;
    }

    public void BatterieInstaller()
    {
        nbr_batterie--;
        ui_batterie.text = "Batterie : " + nbr_batterie + "/" + max_batterie;
    }

    public void PlayerTakesDamage()
    {
        if (hp_joueur <= 0) return;

        hp_joueur -= 25;
        if (hp_joueur <= 0)
        {
            hp_joueur = 0;
            GameOverUI.instance.Show();
        }
        Debug.Log("PLAYER IS DEAD!");
    }
}
