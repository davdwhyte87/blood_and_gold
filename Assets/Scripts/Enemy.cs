
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamageable
{

    [Header("References")]
    public Transform player;                 
    private NavMeshAgent agent;
                   

    [Header("Settings")]
    public float attackRange = 2.0f;         
    public float attackCooldown = 1.0f;      
    public int attackDamage = 10;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] attackClips;
    [SerializeField] private AudioClip[] walkClips;

    private float nextAttackTime = 0f;
    private bool isAttacking = false;

    public int maxHealth = 30;
    private int currentHealth;
    private bool isDead = false;
    private bool isHead = false;
    private Collider hitCollider;
    private Animator animator;
    private Player playerScript;
    private int zombieHandLayer;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        playerScript = playerObj.GetComponent<Player>();

        currentHealth = maxHealth;
        animator = GetComponent<Animator>();

        Rigidbody[] rigidbodies = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = true;
        }

        zombieHandLayer = LayerMask.NameToLayer("ZombieHand");
    }

    
    void Update()
    {
        if (isDead)
        {
            return;
        }
        float distance = Vector3.Distance(transform.position, player.position);

        if (playerScript.GetIsDead())
        {
            agent.isStopped = true;

        }
        if (distance <= attackRange)
        {
            animator.SetBool("Run", false);
            // Stop moving while attacking
            agent.isStopped = true;

            // Attack with cooldown
            if (Time.time >= nextAttackTime && !isAttacking)
            {
                
                Attack();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else
        {
            animator.SetBool("Run", true);
            // Resume moving and set destination to player
            agent.isStopped = false;
     
            agent.SetDestination(player.position);
        }

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0; // keep upright
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }


    }

    void Attack()
    {
        

        // Damage the player
        Player playerScript = player.GetComponent<Player>();
        var isPlayerDead = playerScript.GetIsDead();

        if (!isPlayerDead)
        {
            // Trigger attack animation if you have one
            if (animator != null)
            {
                animator.SetTrigger("Attack");

                // attack audio 
                audioSource.PlayOneShot(attackClips[Random.Range(0, attackClips.Length)]);
            }
        }
       
        if (playerScript != null)
        {
            // You can add a TakeDamage method to your Player class
            GameObject mainPlayerObj = GameObject.FindGameObjectWithTag("Player");
            var player = mainPlayerObj.GetComponent<Player>();

        }
        else
        {
            Debug.LogWarning("Player script not found on player GameObject.");
        }
    }

    public void TakeDamage(int damage, Collider collider, Vector3 hitPoint, Vector3 hitNormal)
    {
        currentHealth -= damage;
        hitCollider = collider; // store for use in Die
        if (currentHealth <= 0)
        {
            Die(hitPoint, hitNormal);
        }
        else
        {
            animator.SetTrigger("Hit");
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
       
        if (currentHealth <= 0)
        {
            Die1();
        }
        else
        {
            animator.SetTrigger("Hit");
        }
    }

    private void Die(Vector3 hitPoint, Vector3 hitNormal)
    {
        agent.isStopped = true;
        isDead = true;
        GetComponent<Animator>().enabled = false;

        Rigidbody[] rigidbodies = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = false;
        }

        // Apply force to the hit rigidbody (the one attached to the collider that was hit)
        if (hitCollider != null)
        {
            Rigidbody hitRb = hitCollider.GetComponent<Rigidbody>();
            if (hitRb != null)
            {
                // Apply force at the hit point, in the direction of the hit normal
                hitRb.AddForceAtPosition(hitNormal * 5f, hitPoint, ForceMode.Impulse);
            }
        }


        // disable collider 
        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            if (col.CompareTag("zombie_hand"))
                col.enabled = false;
        }
    }


    private void Die1()
    {
        agent.isStopped = true;
        isDead = true;
        //GetComponent<Animator>().enabled = false;

        if (currentHealth <= 0 && isHead)
        {
            animator.SetTrigger("HDead");
            return;
        }
        if (currentHealth <= 0 && !isHead)
        {
            animator.SetTrigger("BDead");
            return;
        }

        if (currentHealth > 0)
        {
            animator.SetTrigger("Hit");
            //animator.ResetTrigger("Hit");
            return;
        }

        Collider[] colliders = GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            if (col.gameObject.layer == zombieHandLayer)
                col.enabled = false;
        }

    }
}
