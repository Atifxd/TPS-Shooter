using UnityEngine;

public class LivingEntity : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    protected float currentHealth;
    protected bool isDead;

    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if (gameObject.CompareTag("Player"))
        {
            UIManager.Instance?.UpdateHealth(currentHealth, 100f);
        }
        Debug.Log(gameObject.name + " took damage! Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    protected virtual void Die()
    {
        isDead = true;
        Debug.Log(gameObject.name + " has died!");
    }
}