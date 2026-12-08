using UnityEngine;

// BRUIT DU JOUEUR : a placer sur le joueur (ou n'importe quel enfant qui bouge avec lui).
// Mesure la vitesse a partir du deplacement reel : marche quel que soit le systeme de mouvement.
public class BruitJoueur : MonoBehaviour
{
    [Header("Portee du bruit (metres)")]
    [SerializeField] private float porteeMarche = 7f;
    [SerializeField] private float porteeCourse = 15f;

    [Header("Seuils de vitesse (m/s)")]
    [SerializeField] private float vitesseMinimale = 0.5f;
    [SerializeField] private float seuilCourse = 4.2f;

    [Header("Rythme des pas")]
    [SerializeField] private float intervallePasMarche = 0.55f;
    [SerializeField] private float intervallePasCourse = 0.35f;

    private Vector3 positionPrecedente;
    private float minuterie;

    private void Start()
    {
        positionPrecedente = transform.position;
    }

    private void Update()
    {
        Vector3 delta = transform.position - positionPrecedente;
        positionPrecedente = transform.position;
        if (Time.deltaTime <= 0f) return;

        float vitesse = new Vector2(delta.x, delta.z).magnitude / Time.deltaTime;

        if (vitesse < vitesseMinimale)
        {
            minuterie = 0f;
            return;
        }

        minuterie -= Time.deltaTime;
        if (minuterie > 0f) return;

        bool court = vitesse >= seuilCourse;
        minuterie = court ? intervallePasCourse : intervallePasMarche;
        SystemeBruit.Emettre(transform.position, court ? porteeCourse : porteeMarche);
    }
}