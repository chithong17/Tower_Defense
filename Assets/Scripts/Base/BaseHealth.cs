using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    public float maxHealth = 20f;
    public float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0f)
        {
            currentHealth = 0f;
        }

        Debug.Log("Base Health: " + currentHealth + " / " + maxHealth);
    }
}
