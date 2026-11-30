using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [SerializeField] private NavMeshAgent agent;

    [SerializeField] private Transform player;

    [SerializeField] private LayerMask whatIsGround, whatIsPlayer;

    [SerializeField] private GameObject Projectile;

    [SerializeField] private float Health;

    //Patrolling
    [SerializeField] private Vector3 walkPoint;
    bool walkPointSet;
    [SerializeField] private float walkPointRange;

    //Melee
    [SerializeField] private Transform meleePoint;
    [SerializeField] private float meleeRadius = 1.2f;
    [SerializeField] private int meleeDamage = 12;
    [SerializeField] private float meleeCooldown = 10f;

    //UI
    [Header("Health Bar UI")]
    [SerializeField] private Transform healthBarCanvas;
    [SerializeField] private Slider healthSlider;
    private Transform mainCameraTransform;

    //Attacking
    [SerializeField] private float timeBetweenAttacks;
    bool alreadyAttacked;

    //States
    [SerializeField] private float sightRange, attackRange;
    [SerializeField] private bool playerInSightRange, playerInAttackRange, playerInMeleeRange;

    [Header("EnemyData")]
    [SerializeField] private EnemyData enemyData;

    private void Awake()
    {
        player = GameObject.Find("MainPlayer").transform;
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }

        if (healthSlider != null)
        {
            healthSlider.maxValue = Health;
            healthSlider.value = Health;
        }
    }

    private void Update()
    {
        //Check for sight and attack range

        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
        playerInMeleeRange = Physics.CheckSphere(transform.position, meleeRadius, whatIsPlayer);

        if (playerInMeleeRange)
        {
            MeleeAttack();
        }
        else if (playerInAttackRange)
        {
            AttackPlayer();
        }
        else if (playerInSightRange)
        {
            ChasePlayer();
        }
        else
        {
            Patrolling();
        }
    }
           private void LateUpdate()
    {
        if (healthBarCanvas != null && mainCameraTransform != null)
        {
            healthBarCanvas.LookAt(healthBarCanvas.position + mainCameraTransform.forward);
        }
    }

    private void Patrolling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
            agent.SetDestination(walkPoint);

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        //Walkpoint reached
        if (distanceToWalkPoint.magnitude < 1f)
            walkPointSet = false;
    }
    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
            walkPointSet = true;
    }
    private void ChasePlayer()
    {
        agent.SetDestination(player.position);
    }
    private void AttackPlayer()
    {
        agent.SetDestination(transform.position);
        transform.LookAt(player);

        if (alreadyAttacked)
            return;

        GameObject newProjectile = Instantiate(Projectile, transform.position, Quaternion.identity);

        Rigidbody rb = newProjectile.GetComponent<Rigidbody>();

        rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
        rb.AddForce(transform.up * 8f, ForceMode.Impulse);

        alreadyAttacked = true;
        Invoke(nameof(ResetAttack), timeBetweenAttacks);
    }

    private void MeleeAttack()
    {
        agent.SetDestination(transform.position);
        transform.LookAt(player);

        if (alreadyAttacked)
            return;

        Debug.Log("Melee attack performed!");

        Vector3 hitOrigin = meleePoint != null
            ? meleePoint.position
            : transform.position;

        Collider[] hitPlayers = Physics.OverlapSphere(
            hitOrigin,
            meleeRadius,
            whatIsPlayer
        );

        Debug.Log("Players detected: " + hitPlayers.Length);

        foreach (Collider collider in hitPlayers)
        {
            Debug.Log("Hit registered");

            Health playerHealth = collider.GetComponentInParent<Health>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(meleeDamage);
                Debug.Log("Player took " + meleeDamage + " damage!");
            }
            else
            {
                Debug.LogWarning("Player detected, but no Health component found!");
            }
        }

        alreadyAttacked = true;
        Invoke(nameof(ResetAttack), meleeCooldown);
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    private void TakeDamage(int damage)
    {
        Health -= damage;

        if (Health < 0) Invoke(nameof(DestroyEnemy), 2f);
    }
    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);

        Gizmos.color = Color.green;

        Vector3 hitOrigin = meleePoint != null
            ? meleePoint.position
            : transform.position;

        Gizmos.DrawWireSphere(hitOrigin, meleeRadius);
    }
}
