using UnityEngine;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 10f;
    public float currentHealth;
    public int goldReward = 5;

    [SerializeField] private EnemyHealthBar healthBar;

    private CurrencyManager currencyManager;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private void Start()
    {
        currentHealth = maxHealth;
        currencyManager = FindAnyObjectByType<CurrencyManager>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        if (healthBar == null)
        {
            healthBar = GetComponentInChildren<EnemyHealthBar>();
        }

        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, maxHealth);
        }
        else
        {
            Debug.LogWarning("EnemyHealthBar is missing on " + gameObject.name);
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        Debug.Log("Enemy HP: " + currentHealth + "/" + maxHealth);

        if (healthBar != null)
        {
            healthBar.UpdateHealthBar(currentHealth, maxHealth);
        }
        else
        {
            Debug.LogWarning("Cannot update health bar because healthBar is null on " + gameObject.name);
        }

        if (spriteRenderer != null)
        {
            StopAllCoroutines();
            StartCoroutine(FlashOnHit());
        }

        if (currentHealth <= 0f)
        {
            GiveGoldReward();
            Destroy(gameObject);
        }
    }

    private void GiveGoldReward()
    {
        if (currencyManager != null)
        {
            currencyManager.AddGold(goldReward);
        }
    }

    private IEnumerator FlashOnHit()
    {
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }
}