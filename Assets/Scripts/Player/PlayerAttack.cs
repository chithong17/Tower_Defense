using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    [Header("Animators")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Animator slashAnimator;

    [Header("Slash Effect")]
    [SerializeField] private GameObject slashEffectObject;
    [SerializeField] private float slashShowTime = 1;

    [Header("Attack Damage")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float lightAttackDamage = 2f;
    [SerializeField] private float heavyAttackDamage = 5f;
    [SerializeField] private float attackRange = 0.8f;
    [SerializeField] private LayerMask enemyLayer;

    private PlayerInput playerInput;
    private InputAction lightAttackAction;
    private InputAction heavyAttackAction;

    private void Awake()
    {
        if (playerAnimator == null)
        {
            playerAnimator = GetComponent<Animator>();
        }

        if (slashEffectObject == null)
        {
            Transform slashEffect = transform.Find("SlashEffect");

            if (slashEffect != null)
            {
                slashEffectObject = slashEffect.gameObject;
            }
        }

        if (slashAnimator == null && slashEffectObject != null)
        {
            slashAnimator = slashEffectObject.GetComponent<Animator>();
        }

        if (attackPoint == null)
        {
            Transform foundAttackPoint = transform.Find("AttackPoint");

            if (foundAttackPoint != null)
            {
                attackPoint = foundAttackPoint;
            }
        }

        if (slashEffectObject != null)
        {
            slashEffectObject.SetActive(false);
        }

        playerInput = GetComponent<PlayerInput>();
    }

    private void OnEnable()
    {
        if (playerInput == null || playerInput.actions == null)
        {
            return;
        }

        lightAttackAction = playerInput.actions["LightAttack"];
        heavyAttackAction = playerInput.actions["HeavyAttack"];
    }

    private void Update()
    {
        if (lightAttackAction != null && lightAttackAction.WasPressedThisFrame())
        {
            LightAttack();
        }

        if (heavyAttackAction != null && heavyAttackAction.WasPressedThisFrame())
        {
            HeavyAttack();
        }
    }

    private void LightAttack()
    {
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("LightAttack");
        }

        ShowSlash();
        DealDamage(lightAttackDamage);
    }

    private void HeavyAttack()
    {
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("HeavyAttack");
        }

        ShowSlash();
        DealDamage(heavyAttackDamage);
    }

    private void ShowSlash()
    {
        if (slashEffectObject == null)
        {
            Debug.LogWarning("Không tìm thấy SlashEffect.");
            return;
        }

        StopCoroutine(nameof(HideSlashAfterDelay));

        slashEffectObject.SetActive(true);

        if (slashAnimator != null)
        {
            slashAnimator.Play("Slash_Forward", 0, 0f);
        }

        StartCoroutine(HideSlashAfterDelay());
    }

    private IEnumerator HideSlashAfterDelay()
    {
        yield return new WaitForSeconds(slashShowTime);

        if (slashEffectObject != null)
        {
            slashEffectObject.SetActive(false);
        }
    }

    private void DealDamage(float damage)
    {
        if (attackPoint == null)
        {
            Debug.LogWarning("AttackPoint chưa được gán trong PlayerAttack.");
            return;
        }

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            enemyLayer
        );

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponentInParent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}