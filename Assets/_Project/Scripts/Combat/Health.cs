using UnityEngine;

// Shared health script - used by BOTH the player and the enemies.
// When the health changes it notifies the other scripts on the same GameObject:
//   "OnDamaged" - got hit but still alive
//   "OnDied"    - health reached 0
public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;

    private static string DamagedMessage = "OnDamaged";
    private static string DiedMessage = "OnDied";

    private int currentHealth;

    void Awake()
    {
        if (maxHealth <= 0)
        {
            Debug.LogWarning($"{name}: maxHealth must be bigger than 0, using 100 instead.");
            maxHealth = 100;
        }

        currentHealth = maxHealth;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning($"{name}: damage must be bigger than 0 (got {amount}).");
            return;
        }

        // already dead - ignore extra hits
        if (IsDead())
            return;

        // health never drops below 0
        currentHealth = Mathf.Max(currentHealth - amount, 0);

        Debug.Log($"{name} health = {currentHealth}");

        if (IsDead())
            SendMessage(DiedMessage, SendMessageOptions.DontRequireReceiver);
        else
            SendMessage(DamagedMessage, SendMessageOptions.DontRequireReceiver);
    }
}
