using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 3.0f;

    [Header("Punch")]
    [SerializeField] private int punchDamage = 50;
    [SerializeField] private PunchHitbox punchHitbox;
    [SerializeField] private string punchState = "PlayerPunch";

    private static string IsWalking = "IsWalking";
    private static string PunchTrigger = "Punch";

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 movement = Vector2.zero;
    private float originalScaleX = 1f;
    private bool isDead = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (rb == null) Debug.LogError($"{name}: missing Rigidbody2D.");
        if (animator == null) Debug.LogError($"{name}: missing Animator.");
        if (GetComponent<Health>() == null) Debug.LogError($"{name}: missing Health.");

        if (speed < 0)
        {
            Debug.LogWarning($"{name}: speed can't be negative, using 0.");
            speed = 0;
        }

        originalScaleX = Mathf.Abs(transform.localScale.x);

        // find the hitbox even if it's inactive
        if (punchHitbox == null)
            punchHitbox = GetComponentInChildren<PunchHitbox>(true);

        if (punchHitbox == null)
        {
            Debug.LogError($"{name}: no PunchHitbox found in children.");
        }
        else
        {
            punchHitbox.SetDamage(punchDamage);
            punchHitbox.gameObject.SetActive(false); // the punch animation turns it on
        }
    }

    void Update()
    {
        movement = Vector2.zero;

        if (animator == null)
            return;

        // no control after the game ended
        if (isDead || IsGameOver())
        {
            animator.SetBool(IsWalking, false);
            return;
        }

        if (Keyboard.current == null || Mouse.current == null)
            return;

        ReadMovementInput();

        animator.SetBool(IsWalking, movement.sqrMagnitude > 0);

        // punch on left click (only if not already punching)
        if (Mouse.current.leftButton.wasPressedThisFrame && !IsPunching())
            animator.SetTrigger(PunchTrigger);

        FaceMovementDirection();
    }

    private void FixedUpdate()
    {
        if (rb == null)
            return;

        rb.MovePosition(rb.position + Time.fixedDeltaTime * speed * movement);
    }

    private void ReadMovementInput()
    {
        var dValue = Keyboard.current.dKey.value;
        var aValue = Keyboard.current.aKey.value;
        var wValue = Keyboard.current.wKey.value;
        var sValue = Keyboard.current.sKey.value;

        movement += dValue * Vector2.right;
        movement += aValue * Vector2.left;
        movement += wValue * Vector2.up;
        movement += sValue * Vector2.down;

        // same speed on diagonals
        if (movement.sqrMagnitude > 1)
            movement.Normalize();
    }

    private void FaceMovementDirection()
    {
        // keep the last direction when standing still
        if (movement.x < 0)
            transform.localScale = new Vector3(-originalScaleX, transform.localScale.y, transform.localScale.z);
        else if (movement.x > 0)
            transform.localScale = new Vector3(originalScaleX, transform.localScale.y, transform.localScale.z);
    }

    private bool IsPunching()
    {
        return !UtilityFunctions.IsAnimationFinished(animator, punchState);
    }

    private bool IsGameOver()
    {
        return GameManager.Instance != null && GameManager.Instance.IsGameOver();
    }

    // called by Health (SendMessage) when health reaches 0
    private void OnDied()
    {
        isDead = true;
        movement = Vector2.zero;

        if (punchHitbox != null)
            punchHitbox.gameObject.SetActive(false);

        if (GameManager.Instance != null)
            GameManager.Instance.ShowResult(false);
        else
            Debug.LogWarning("Player died but there is no GameManager in the scene.");
    }
}
