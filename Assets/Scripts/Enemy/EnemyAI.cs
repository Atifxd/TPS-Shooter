using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Chasing,
        Attacking
    }

    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1f;

    private EnemyState currentState;
    private NavMeshAgent agent;
    private Transform player;
    private LivingEntity playerEntity;
    private float lastAttackTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        currentState = EnemyState.Idle;

        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerEntity = playerObject.GetComponent<LivingEntity>();
        }
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        switch (currentState)
        {
            case EnemyState.Idle:
                HandleIdle(distanceToPlayer);
                break;
            case EnemyState.Chasing:
                HandleChasing(distanceToPlayer);
                break;
            case EnemyState.Attacking:
                HandleAttacking(distanceToPlayer);
                break;
        }
    }

    private void HandleIdle(float distance)
    {
        agent.isStopped = true;
        if (distance <= detectionRange)
        {
            Debug.Log(gameObject.name + " spotted the player! Chasing!");
            currentState = EnemyState.Chasing;
        }
    }

    private void HandleChasing(float distance)
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);

        if (distance <= attackRange)
        {
            Debug.Log(gameObject.name + " is attacking!");
            currentState = EnemyState.Attacking;
        }
        else if (distance > detectionRange)
        {
            Debug.Log(gameObject.name + " lost the player. Going idle.");
            currentState = EnemyState.Idle;
        }
    }

    private void HandleAttacking(float distance)
    {
        agent.isStopped = true;
        transform.LookAt(player);

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            lastAttackTime = Time.time;
            if (playerEntity != null)
            {
                playerEntity.TakeDamage(attackDamage);
                Debug.Log(gameObject.name + " attacked the player!");
            }
        }

        if (distance > attackRange)
            currentState = EnemyState.Chasing;
    }
}