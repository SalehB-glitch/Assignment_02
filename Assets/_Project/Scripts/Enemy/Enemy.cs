using System.Collections;
using UnityEngine;

// Base enemy logic. Used by the "Enemy_Normal" prefab and by its
// prefab variant "Enemy_Strong" (which overrides attackDamage + tintColor).
public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool spriteFacesRight = true;
    [SerializeField] private bool useWalkAnimation = true;

    [Header("Attack")]
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float timeBetweenAttacks = 2f;
    [SerializeField] private PunchHitbox punchHitbox;

    [Header("Enemy Type Look")]
    [SerializeField] private Color tintColor = Color.white;

    [Header("Animator State Names")]
    [SerializeField] private string punchState = "EnemyPunch";
    [SerializeField] private string hurtState = "EnemyHurt";
    [SerializeField] private string dieState = "EnemyDie";
    [SerializeField] private float animationStartTimeout = 0.5f;

    [Header("Bonus - Blink & Disappear After Death")]
    [SerializeField] private bool blinkAndDisappear = true;
    [SerializeField] private float blinkDuration = 1f;
    [SerializeField] private int blinkCount = 5;

    private static string IsWalking = "IsWalking";

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;

    private Transform player;
    private Health playerHealth;

    private Vector2 moveDirection = Vector2.zero;
    private float originalScaleX = 1f;

    private bool playerInRange = false;
    private bool isHurt = false;
    private bool isDead = false;

    private Coroutine attackCoroutine;
    private Coroutine hurtCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        if (rb == null) Debug.LogError($"{name}: missing Rigidbody2D.");
        if (animator == null) Debug.LogError($"{name}: missing Animator.");
        if (sr == null) Debug.LogError($"{name}: missing SpriteRenderer.");
        if (GetComponent<Health>() == null) Debug.LogError($"{name}: missing Health.");

        ValidateValues();

        originalScaleX = Mathf.Abs(transform.localScale.x);

        // enemy type color (white = normal, green = strong)
        if (sr != null)
            sr.color = tintColor;

        if (punchHitbox == null)
            punchHitbox = GetComponentInChildren<PunchHitbox>(true);

        if (punchHitbox == null)
        {
            Debug.LogError($"{name}: no PunchHitbox found in children.");
        }
        else
        {
            punchHitbox.SetDamage(attackDamage);
            punchHitbox.gameObject.SetActive(false); // the punch animation turns it on
        }
    }

    void Start()
    {
        // the enemy is spawned at run-time, so we find the player by tag
        GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag);

        if (playerObject == null)
        {
            Debug.LogError($"{name}: no GameObject with tag '{playerTag}' in the scene.");
            return;
        }

        player = playerObject.transform;
        playerHealth = playerObject.GetComponent<Health>();

        if (playerHealth == null)
            Debug.LogError($"{name}: the player has no Health component.");
    }

    void Update()
    {
        moveDirection = Vector2.zero;

        if (isDead || animator == null)
            return;

        // player dead / game over / no player -> stop and stay idle
        if (!CanFight())
        {
            StopAttacking();
            SetWalking(false);
            return;
        }

        FacePlayer();

        // can't move or attack while hurt (the hurt coroutine handles it)
        if (isHurt)
        {
            SetWalking(false);
            return;
        }

        if (playerInRange)
        {
            SetWalking(false);

            if (attackCoroutine == null)
                StartAttacking();
        }
        else
        {
            // resume chasing when the player leaves the range
            StopAttacking();
            moveDirection = ((Vector2)player.position - rb.position).normalized;
            SetWalking(true);
        }
    }

    private void FixedUpdate()
    {
        if (isDead || rb == null)
            return;

        rb.MovePosition(rb.position + Time.fixedDeltaTime * moveSpeed * moveDirection);
    }

    // ---------------- Range (called by EnemyAttackRange) ----------------

    public void SetPlayerInRange(bool inRange)
    {
        playerInRange = inRange;
    }

    // ---------------- Attack ----------------

    private void StartAttacking()
    {
        StopAttacking();
        attackCoroutine = StartCoroutine(AttackRoutine());
    }

    private void StopAttacking()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
        }

        DisableHitbox();
    }

    private IEnumerator AttackRoutine()
    {
        while (playerInRange && CanFight())
        {
            // wait between attacks (restarts from 0 every time the routine restarts)
            yield return new WaitForSeconds(timeBetweenAttacks);

            if (!playerInRange || !CanFight() || isHurt || isDead)
                break;

            animator.Play(punchState, 0, 0f);
            yield return WaitForAnimationToFinish(punchState);
        }

        attackCoroutine = null;
    }

    // ---------------- Hurt ----------------

    // called by Health (SendMessage) when the enemy gets hit and is still alive
    private void OnDamaged()
    {
        if (isDead)
            return;

        // getting hurt cancels the attack coroutine and resets its timer
        StopAttacking();

        if (hurtCoroutine != null)
            StopCoroutine(hurtCoroutine);

        hurtCoroutine = StartCoroutine(HurtRoutine());
    }

    private IEnumerator HurtRoutine()
    {
        isHurt = true;
        SetWalking(false);

        animator.Play(hurtState, 0, 0f);
        yield return WaitForAnimationToFinish(hurtState);

        isHurt = false;
        hurtCoroutine = null;
        // Update() will start a new attack routine (with a fresh timer) if the player is still in range
    }

    // ---------------- Death ----------------

    // called by Health (SendMessage) when health reaches 0
    private void OnDied()
    {
        if (isDead)
            return;

        isDead = true;
        isHurt = false;
        moveDirection = Vector2.zero;

        StopAttacking();

        if (hurtCoroutine != null)
        {
            StopCoroutine(hurtCoroutine);
            hurtCoroutine = null;
        }

        SetWalking(false);
        animator.Play(dieState, 0, 0f);

        // stays on the ground - no more physics / collisions
        if (rb != null)
            rb.simulated = false;

        if (GameManager.Instance != null)
            GameManager.Instance.ShowResult(true);
        else
            Debug.LogWarning("Enemy died but there is no GameManager in the scene.");

        if (blinkAndDisappear)
            StartCoroutine(BlinkAndDisappearRoutine());
    }

    // Bonus: after the die animation, blink a few times for 1 second and disappear
    private IEnumerator BlinkAndDisappearRoutine()
    {
        yield return WaitForAnimationToFinish(dieState);

        if (sr != null)
        {
            float blinkInterval = blinkDuration / (blinkCount * 2);

            for (int i = 0; i < blinkCount * 2; i++)
            {
                sr.enabled = !sr.enabled;
                yield return new WaitForSeconds(blinkInterval);
            }
        }

        Destroy(gameObject);
    }

    // ---------------- Helpers ----------------

    // waits until the state starts playing, then until it finishes
    private IEnumerator WaitForAnimationToFinish(string stateName)
    {
        float timer = 0f;

        while (!UtilityFunctions.IsAnimationPlaying(animator, stateName) && timer < animationStartTimeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        while (!UtilityFunctions.IsAnimationFinished(animator, stateName))
            yield return null;
    }

    private bool CanFight()
    {
        if (player == null || playerHealth == null)
            return false;

        if (playerHealth.IsDead())
            return false;

        if (GameManager.Instance != null && GameManager.Instance.IsGameOver())
            return false;

        return true;
    }

    private void FacePlayer()
    {
        bool playerIsLeft = player.position.x < transform.position.x;
        bool faceLeft = spriteFacesRight ? playerIsLeft : !playerIsLeft;

        float scaleX = faceLeft ? -originalScaleX : originalScaleX;
        transform.localScale = new Vector3(scaleX, transform.localScale.y, transform.localScale.z);
    }

    private void SetWalking(bool walking)
    {
        if (useWalkAnimation && animator != null)
            animator.SetBool(IsWalking, walking);
    }

    private void DisableHitbox()
    {
        if (punchHitbox != null)
            punchHitbox.gameObject.SetActive(false);
    }

    private void ValidateValues()
    {
        if (moveSpeed < 0)
        {
            Debug.LogWarning($"{name}: moveSpeed can't be negative, using 0.");
            moveSpeed = 0;
        }

        if (attackDamage <= 0)
        {
            Debug.LogWarning($"{name}: attackDamage must be bigger than 0, using 30.");
            attackDamage = 30;
        }

        if (timeBetweenAttacks < 0)
        {
            Debug.LogWarning($"{name}: timeBetweenAttacks can't be negative, using 2.");
            timeBetweenAttacks = 2f;
        }

        if (blinkDuration <= 0)
            blinkDuration = 1f;

        if (blinkCount <= 0)
            blinkCount = 5;
    }
}
