using UnityEngine;

public class EnemyFast : Enemy
{
    [SerializeField] private float fastSpeed = 6f;
    [SerializeField] private float fastDetectionRange = 10f;

    protected override void Start()
    {
        base.Start();

        detectionRange = fastDetectionRange;

        if (agent != null)
        {
            agent.speed = fastSpeed;
        }
    }
}