using UnityEngine;
using UnityEngine.SceneManagement;

public class Goal : MonoBehaviour
{
    [SerializeField] private string escenaVictoria = "Victoria";

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerControllerClase>() != null)
        {
            SceneManager.LoadScene(escenaVictoria);
        }
    }
}