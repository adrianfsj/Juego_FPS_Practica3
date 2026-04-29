using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [SerializeField] private int life = 100;
    [SerializeField] private bool isPlayer = false;

    public int GetLife()
    {
        return life;
    }

    public bool IsDead()
    {
        return life <= 0;
    }

    public void TakeDamage(int amount)
    {
        life -= amount;

        if (life < 0)
        {
            life = 0;
        }

        Debug.Log(gameObject.name + " vida restante: " + life);

        if (life <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isPlayer)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (!isPlayer && GameManager.instancia != null)
        {
            GameManager.instancia.ComprobarVictoria();
        }
    }
}