using UnityEngine;

public class GoblinAI : MonoBehaviour
{
    [Header("Referințe")]
    public Animator anim;
    public Rigidbody2D rb;
    public Transform attackPoint;
    public LayerMask playerLayer;

    [Header("Raze & Mișcare")]
    public float detectionRange = 6f;
    public float attackRange = 1.3f;
    public float moveSpeed = 3f;

    [Header("Atac Melee")]
    public float attackDamage = 15f;
    public float attackHitRadius = 0.8f;
    public float attackDuration = 1.0f; // Durata animației de atac (1.0s la 10 samples)
    public float attackCooldown = 1.5f;

    private Transform player;
    private float nextAttackTime;
    private float attackEndTime;
    private bool isAttacking = false;
    private float initialScaleX;

    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        initialScaleX = Mathf.Abs(transform.localScale.x);

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        // Deblocare automată când expiră durata animației de atac
        if (isAttacking)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            anim.SetBool("isWalking", false);

            if (Time.time >= attackEndTime)
            {
                isAttacking = false;
            }
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // 1. În raza de atac -> Se oprește și atacă
        if (distanceToPlayer <= attackRange)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            anim.SetBool("isWalking", false);
            FacePlayer();

            if (Time.time >= nextAttackTime)
            {
                StartAttack();
            }
        }
        // 2. În raza de detecție -> Urmărește jucătorul
        else if (distanceToPlayer <= detectionRange)
        {
            FacePlayer();
            float dir = Mathf.Sign(player.position.x - transform.position.x);
            rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
            anim.SetBool("isWalking", true);
        }
        // 3. Departe -> Idle
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            anim.SetBool("isWalking", false);
        }
    }

    void FacePlayer()
    {
        float dir = Mathf.Sign(player.position.x - transform.position.x);
        transform.localScale = new Vector3(dir * initialScaleX, transform.localScale.y, transform.localScale.z);
    }

    void StartAttack()
    {
        isAttacking = true;
        attackEndTime = Time.time + attackDuration;
        nextAttackTime = Time.time + attackCooldown;
        anim.ResetTrigger("Attack");
        anim.SetTrigger("Attack");
    }

    // Apelat din Animation Event pe frame-ul 5 (tăietura luminoasă)
    public void DealMeleeDamage()
    {
        if (attackPoint == null) return;

        Collider2D hitPlayer = Physics2D.OverlapCircle(attackPoint.position, attackHitRadius, playerLayer);
        if (hitPlayer != null)
        {
            PlayerHealth pHealth = hitPlayer.GetComponent<PlayerHealth>();
            if (pHealth != null)
            {
                pHealth.TakeDamage(attackDamage);
            }
        }
    }

    // Păstrat în caz că ai deja event-ul pe ultimul frame, ca să nu dea eroare în consolă
    public void FinishAttack()
    {
        isAttacking = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (attackPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(attackPoint.position, attackHitRadius);
        }
    }
}