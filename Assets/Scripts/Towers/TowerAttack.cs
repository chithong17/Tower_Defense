using UnityEngine;
using System.Collections;

public class TowerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 3f;
    public float attackDamage = 1f;
    public float attackCooldown = 1f;

    [Header("References")]
    [SerializeField] private TowerArcherVisual archerVisual;
    [SerializeField] private GameObject rangeCircle;
    [SerializeField] private LineRenderer rangeLine;

    [Header("Upgrade Settings")]
    [SerializeField] private int level = 1;
    [SerializeField] private int maxLevel = 3;
    [SerializeField] private int upgradeCost = 20;

    [SerializeField] private float damageIncreasePerLevel = 1f;
    [SerializeField] private float rangeIncreasePerLevel = 0.5f;
    [SerializeField] private float cooldownDecreasePerLevel = 0.1f;

    private float cooldownTimer;

    public int Level => level;
    public int UpgradeCost => upgradeCost;
    public bool CanUpgrade => level < maxLevel;

    public float AttackDamage => attackDamage;
    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;

    private void Start()
    {
        UpdateTowerVisual();
    }

    private void Update()
    {
        cooldownTimer -= Time.deltaTime;

        if (cooldownTimer > 0f)
        {
            return;
        }

        EnemyHealth targetEnemy = FindFirstEnemyInRange();

        if (targetEnemy == null)
        {
            return;
        }

        if (archerVisual != null)
        {
            archerVisual.PlayShoot(targetEnemy, attackDamage);
        }

        cooldownTimer = attackCooldown;
    }

    public bool TryUpgrade()
    {
        if (!CanUpgrade)
        {
            Debug.Log("Tower is already max level.");
            return false;
        }

        CurrencyManager currencyManager = FindAnyObjectByType<CurrencyManager>();

        if (currencyManager == null)
        {
            Debug.LogWarning("CurrencyManager not found.");
            return false;
        }

        if (!currencyManager.SpendGold(upgradeCost))
        {
            Debug.Log("Not enough gold to upgrade.");
            return false;
        }

        level++;

        attackDamage += damageIncreasePerLevel;
        attackRange += rangeIncreasePerLevel;
        attackCooldown = Mathf.Max(0.2f, attackCooldown - cooldownDecreasePerLevel);

        upgradeCost += 15;

        UpdateTowerVisual();
        if (rangeCircle != null && rangeCircle.activeSelf)
        {
            ShowRangeCircle();
        }

        StartCoroutine(UpgradePopEffect());
        Debug.Log("Tower upgraded to level " + level);
        return true;
    }

    private IEnumerator UpgradePopEffect()
    {
        Vector3 originalScale = transform.localScale;

        transform.localScale = originalScale * 1.15f;
        yield return new WaitForSeconds(0.1f);

        transform.localScale = originalScale;
    }

    private void UpdateTowerVisual()
    {
        Transform towerBase = transform.Find("TowerBase");
        Transform archerVisual = transform.Find("ArcherVisual");

        SpriteRenderer towerBaseRenderer = towerBase != null ? towerBase.GetComponent<SpriteRenderer>() : null;
        SpriteRenderer archerRenderer = archerVisual != null ? archerVisual.GetComponent<SpriteRenderer>() : null;

        if (level == 1)
        {
            if (towerBase != null)
            {
                towerBase.localScale = new Vector3(1f, 1f, 1f);
            }

            if (archerVisual != null)
            {
                archerVisual.localScale = new Vector3(1f, 1f, 1f);
                archerVisual.localPosition = new Vector3(0f, 0.53f, 0f);
            }

            if (towerBaseRenderer != null)
            {
                towerBaseRenderer.color = Color.white;
            }

            if (archerRenderer != null)
            {
                archerRenderer.color = Color.white;
            }
        }
        else if (level == 2)
        {
            if (towerBase != null)
            {
                towerBase.localScale = new Vector3(1.08f, 1.08f, 1f);
            }

            if (archerVisual != null)
            {
                archerVisual.localScale = new Vector3(1.08f, 1.08f, 1f);
                archerVisual.localPosition = new Vector3(0f, 0.62f, 0f);
            }

            if (towerBaseRenderer != null)
            {
                towerBaseRenderer.color = new Color(1f, 0.92f, 0.55f, 1f);
            }

            if (archerRenderer != null)
            {
                archerRenderer.color = new Color(1f, 0.96f, 0.75f, 1f);
            }
        }
        else if (level == 3)
        {
            if (towerBase != null)
            {
                towerBase.localScale = new Vector3(1.16f, 1.16f, 1f);
            }

            if (archerVisual != null)
            {
                archerVisual.localScale = new Vector3(1.16f, 1.16f, 1f);
                archerVisual.localPosition = new Vector3(0f, 0.72f, 0f);
            }

            if (towerBaseRenderer != null)
            {
                towerBaseRenderer.color = new Color(1f, 0.65f, 0.35f, 1f);
            }

            if (archerRenderer != null)
            {
                archerRenderer.color = new Color(1f, 0.82f, 0.55f, 1f);
            }
        }
    }

    private EnemyHealth FindFirstEnemyInRange()
    {
        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        );

        foreach (EnemyHealth enemy in enemies)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);

            if (distanceToEnemy <= attackRange)
            {
                return enemy;
            }
        }

        return null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    public void ShowRangeCircle()
    {
        Debug.Log("ShowRangeCircle called");

        if (rangeCircle == null)
        {
            Debug.LogWarning("Range Circle is missing.");
            return;
        }

        if (rangeLine == null)
        {
            Debug.LogWarning("Range Line is missing.");
            return;
        }

        rangeCircle.SetActive(true);

        // Reset để vòng luôn nằm đúng tâm trụ
        rangeCircle.transform.localPosition = Vector3.zero;
        rangeCircle.transform.localRotation = Quaternion.identity;
        rangeCircle.transform.localScale = Vector3.one;

        int pointCount = 100;
        rangeLine.positionCount = pointCount;

        for (int i = 0; i < pointCount; i++)
        {
            float angle = i * Mathf.PI * 2f / pointCount;

            float x = Mathf.Cos(angle) * attackRange;
            float y = Mathf.Sin(angle) * attackRange;

            rangeLine.SetPosition(i, new Vector3(x, y, 0f));
        }
    }

    public void HideRangeCircle()
    {
        if (rangeCircle == null)
        {
            return;
        }

        rangeCircle.SetActive(false);
    }

    public void AddDamage(float amount)
    {
        attackDamage += amount;
    }

    public void AddRange(float amount)
    {
        attackRange += amount;

        if (rangeCircle != null && rangeCircle.activeSelf)
        {
            ShowRangeCircle();
        }
    }

    public void MultiplyCooldown(float multiplier)
    {
        attackCooldown *= multiplier;
        attackCooldown = Mathf.Max(0.2f, attackCooldown);
    }
}