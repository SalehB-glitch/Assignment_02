using UnityEngine;

// Put this on a CHILD object (e.g. "PunchHitbox") that has a trigger Collider2D.
// The object is INACTIVE by default and the punch animation clip turns it
// on (on the hit frames) and off again - so hits are detected only during the punch.
// Shared by the player and the enemy - only the damage and target tag are different.
public class PunchHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 50;
    [SerializeField] private string targetTag = "Enemy";

    // make sure one punch hits only once
    private bool hasHit = false;

    void Awake()
    {
        Collider2D hitboxCollider = GetComponent<Collider2D>();

        if (hitboxCollider == null)
            Debug.LogError($"{name}: PunchHitbox needs a Collider2D.");
        else if (!hitboxCollider.isTrigger)
            Debug.LogWarning($"{name}: the PunchHitbox collider should be marked as 'Is Trigger'.");

        if (string.IsNullOrEmpty(targetTag))
            Debug.LogError($"{name}: targetTag is empty.");
    }

    // called every time the punch animation activates the hitbox
    void OnEnable()
    {
        hasHit = false;
    }

    public void SetDamage(int newDamage)
    {
        if (newDamage <= 0)
        {
            Debug.LogWarning($"{name}: damage must be bigger than 0 (got {newDamage}).");
            return;
        }

        damage = newDamage;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit)
            return;

        if (!other.CompareTag(targetTag))
            return;

        Health targetHealth = other.GetComponent<Health>();
        if (targetHealth == null)
        {
            Debug.LogWarning($"{other.name} has tag '{targetTag}' but no Health component.");
            return;
        }

        hasHit = true;
        targetHealth.TakeDamage(damage);
    }
}
