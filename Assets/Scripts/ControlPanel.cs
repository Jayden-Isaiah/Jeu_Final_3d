using UnityEngine;

public class Fusible : MonoBehaviour
{

    [SerializeField] private GameObject fusible_1;
    [SerializeField] private GameObject fusible_2;
    [SerializeField] private GameObject fusible_3;
    [SerializeField] private Renderer fusibleStatusLight;
    [SerializeField] private GameObject porte;
    public bool isOn;
    private int total_batterie = 0;

    void Start()
    {
        fusible_1.SetActive(false);
        fusible_2.SetActive(false);
        fusible_3.SetActive(false);
        fusibleStatusLight.material.color = Color.red;
        isOn = false;
        porte.SetActive(true);
    }

    void Update()
    {
        if (isOn) fusibleStatusLight.material.color = Color.green;
        else fusibleStatusLight.material.color = Color.red;
    }

    private void OnTriggerStay(Collider other)
    {
        total_batterie = GameManager.instance.nbr_batterie;
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E) && total_batterie > 0)
        {
            GameManager.instance.BatterieInstaller();

            if (!fusible_1.activeSelf)
            {
                fusible_1.SetActive(true);
                return;
            }
            else if (!fusible_2.activeSelf)
            {
                fusible_2.SetActive(true);
                return;
            }
            else
            {
                fusible_3.SetActive(true);
                isOn = true;
                porte.SetActive(false);
                return;
            }
        }
    }
}
