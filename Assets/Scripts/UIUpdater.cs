using TMPro;
using UnityEngine;

public class UIUpdater : MonoBehaviour
{
    [SerializeField] private Health playerHealth;
    [SerializeField] private TextMeshProUGUI textoVida;
    [SerializeField] private TextMeshProUGUI textoEnemigos;

    void Update()
    {
        if (playerHealth != null)
        {
            textoVida.text = "Vida: " + playerHealth.GetLife();
        }

        if (textoEnemigos != null)
        {
            GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemy");
            textoEnemigos.text = "Enemigos: " + enemigos.Length;
        }
    }
}
