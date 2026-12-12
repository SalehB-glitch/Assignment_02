using UnityEngine;

// Put this on a CHILD object of the enemy ("AttackRange") with a trigger Collider2D.
// It tells the Enemy when the player enters / leaves the attack range.
public class EnemyAttackRange : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private string playerTag = "Player";

    void Awake()
    {
        if (enemy == null)
            enemy = GetComponentInParent<Enemy>();

        if (enemy == null)
            Debug.LogError($"{name}: EnemyAttackRange must be a child of an object with an Enemy script.");

        Collider2D rangeCollider = GetComponent<Collider2D>();
        if (rangeCollider == null)
            Debug.LogError($"{name}: EnemyAttackRange needs a Collider2D.");
        else if (!rangeCollider.isTrigger)
            Debug.LogWarning($"{name}: the range collider should be marked as 'Is Trigger'.");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (enemy != null && other.CompareTag(playerTag))
            enemy.SetPlayerInRange(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (enemy != null && other.CompareTag(playerTag))
            enemy.SetPlayerInRange(false);
    }
}
