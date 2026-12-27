
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float detectionRange = 30f;
    public float attackRange = 2f;
    public float moveSpeed = 3.5f;
    public float damage = 10f;
    public float attackDelay = 1f;

    private float nextAttackTime;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent != null)
            agent.speed = moveSpeed;
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= detectionRange)
        {
            if (agent != null)
                agent.SetDestination(player.position);

            if (distance <= attackRange &&
                Time.time >= nextAttackTime)
            {
                AttackPlayer();
                nextAttackTime = Time.time + attackDelay;
            }
        }
        else if (agent != null)
        {
            agent.ResetPath();
        }
    }

    void AttackPlayer()
    {
        PlayerHealth health =
            player.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }
    }
}
