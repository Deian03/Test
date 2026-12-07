using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WizardCombat : MonoBehaviour
{
    [Header("Referințe")]
    public Animator anim;
    public Transform firePoint;
    public PlayerWallet wallet; // Se ia automat de pe Player

    [Header("Pasiva: Greed / Wealth Power")]
    public float damageBonusPerCoin = 0.0005f; // 0.05% = 0.0005

    [Header("Basic Attack - Coin Toss")]
    public GameObject coinPrefab;
    public float basicBaseDamage = 20f;
    public float basicCooldown = 0.4f;
    private float nextBasicTime;

    [Header("Ability 1 - Money Rain")]
    public GameObject moneyBillPrefab;
    public float moneyRainBaseDamagePerBill = 12f;
    public int billCount = 28;
    public float rainWidth = 11f;
    public float rainHeightOffset = 4.5f;
    public float rainForwardOffset = 0f;
    public float moneyRainCooldown = 4f;
    private float nextMoneyRainTime;

    [Header("Ability 2 - Bounty on Their Head")]
    public GameObject bountyTargetPrefab;
    public float bountyTotalBaseDamage = 120f;
    public float bountySearchRadius = 8f;
    public int maxBountyTargets = 4;
    public float bountyDetonationDelay = 0.6f;
    public float bountyCooldown = 6f;
    public LayerMask enemyLayer;
    private float nextBountyTime;

    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
        if (wallet == null) wallet = GetComponent<PlayerWallet>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null) return;

        // 1. Basic Attack (Click Stânga sau tasta J)
        bool basicPressed = (mouse != null && mouse.leftButton.wasPressedThisFrame) || kb.jKey.wasPressedThisFrame;
        if (basicPressed && Time.time >= nextBasicTime)
        {
            TriggerBasicAttack();
        }

        // 2. Ability 1: Money Rain (Tasta Q sau 1)
        if ((kb.qKey.wasPressedThisFrame || kb.digit1Key.wasPressedThisFrame) && Time.time >= nextMoneyRainTime)
        {
            TriggerMoneyRain();
        }

        // 3. Ability 2: Bounty on Their Head (Tasta E sau 2)
        if ((kb.eKey.wasPressedThisFrame || kb.digit2Key.wasPressedThisFrame) && Time.time >= nextBountyTime)
        {
            TriggerBountyAbility();
        }
    }

    // Calculează damage-ul final cu bonusul pasiv de +0.05% per ban din portofel
    public float CalculateFinalDamage(float baseDamage)
    {
        int coins = (wallet != null) ? wallet.currentCoins : 0;
        float multiplier = 1f + (coins * damageBonusPerCoin);
        return baseDamage * multiplier;
    }

    // --- BASIC ATTACK ---
    void TriggerBasicAttack()
    {
        nextBasicTime = Time.time + basicCooldown;
        anim.ResetTrigger("Attack");
        anim.SetTrigger("Attack");

        StartCoroutine(SpawnCoinDelayed(0.15f));
    }

    IEnumerator SpawnCoinDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnCoinProjectile();
    }

    public void SpawnCoinProjectile()
    {
        if (coinPrefab == null || firePoint == null) return;

        float direction = Mathf.Sign(transform.localScale.x);
        GameObject coin = Instantiate(coinPrefab, firePoint.position, Quaternion.identity);

        CoinProjectile proj = coin.GetComponent<CoinProjectile>();
        if (proj != null)
        {
            proj.Setup(direction, CalculateFinalDamage(basicBaseDamage));
        }
    }

    // --- ABILITY 1: MONEY RAIN ---
    void TriggerMoneyRain()
    {
        nextMoneyRainTime = Time.time + moneyRainCooldown;
        anim.ResetTrigger("MoneyRain");
        anim.SetTrigger("MoneyRain");

        StartCoroutine(SpawnMoneyRainRoutine(0.25f));
    }

    IEnumerator SpawnMoneyRainRoutine(float initialDelay)
    {
        yield return new WaitForSeconds(initialDelay);
        if (moneyBillPrefab == null) yield break;

        float direction = Mathf.Sign(transform.localScale.x);
        Vector2 centerArea = (Vector2)transform.position + new Vector2(direction * rainForwardOffset, rainHeightOffset);
        float damagePerBill = CalculateFinalDamage(moneyRainBaseDamagePerBill);

        for (int i = 0; i < billCount; i++)
        {
            float randomX = Random.Range(-rainWidth / 2f, rainWidth / 2f);
            float randomY = Random.Range(-0.8f, 1.2f);
            Vector2 spawnPos = centerArea + new Vector2(randomX, randomY);

            GameObject bill = Instantiate(moneyBillPrefab, spawnPos, Quaternion.identity);
            MoneyBillProjectile billScript = bill.GetComponent<MoneyBillProjectile>();
            if (billScript != null)
            {
                billScript.damage = damagePerBill;
            }

            if (i % 2 == 1)
            {
                yield return new WaitForSeconds(0.035f);
            }
        }
    }

    // --- ABILITY 2: BOUNTY ON THEIR HEAD ---
    void TriggerBountyAbility()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, bountySearchRadius, enemyLayer);

        if (hits.Length == 0)
        {
            Debug.Log("Bounty: Niciun inamic în rază!");
            return;
        }

        nextBountyTime = Time.time + bountyCooldown;
        anim.ResetTrigger("Bounty");
        anim.SetTrigger("Bounty");

        List<EnemyHealth> targets = new List<EnemyHealth>();
        System.Array.Sort(hits, (a, b) =>
            Vector2.Distance(transform.position, a.transform.position)
            .CompareTo(Vector2.Distance(transform.position, b.transform.position)));

        foreach (var hit in hits)
        {
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy != null && !targets.Contains(enemy))
            {
                targets.Add(enemy);
                if (targets.Count >= maxBountyTargets) break;
            }
        }

        if (targets.Count > 0)
        {
            StartCoroutine(ExecuteBountyRoutine(targets));
        }
    }

    IEnumerator ExecuteBountyRoutine(List<EnemyHealth> targets)
    {
        yield return new WaitForSeconds(0.25f);

        List<GameObject> spawnedMarks = new List<GameObject>();

        foreach (EnemyHealth target in targets)
        {
            if (target != null && bountyTargetPrefab != null)
            {
                Vector3 markPos = target.transform.position + Vector3.up * 0.8f;
                GameObject mark = Instantiate(bountyTargetPrefab, markPos, Quaternion.identity);
                spawnedMarks.Add(mark);
            }
        }

        yield return new WaitForSeconds(bountyDetonationDelay);

        float totalDamage = CalculateFinalDamage(bountyTotalBaseDamage);
        float damagePerTarget = totalDamage / targets.Count;

        foreach (EnemyHealth target in targets)
        {
            if (target != null)
            {
                target.TakeDamage(damagePerTarget);
            }
        }

        foreach (GameObject mark in spawnedMarks)
        {
            if (mark != null) Destroy(mark);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, bountySearchRadius);
    }
}