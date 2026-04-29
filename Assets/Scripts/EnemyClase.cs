using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    protected NavMeshAgent agent;
    protected Transform player;
    protected Health health;

    [SerializeField] protected float stopDistance = 2f;
    [SerializeField] protected float detectionRange = 5f;

    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    protected virtual void Update()
    {
        if (health != null && health.IsDead())
        {
            Destroy(gameObject);
            return;
        }

        if (player == null) return;
        UpdateBehaviour();
    }

    protected virtual void UpdateBehaviour()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRange && distance > stopDistance)
        {
            agent.SetDestination(player.position);
        }
        else
        {
            agent.ResetPath();
        }
    }
}
