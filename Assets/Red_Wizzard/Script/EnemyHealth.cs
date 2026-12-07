using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 200f;
    private float currentHealth;
    private SpriteRenderer sr;

    [Header("Loot la moarte")]
    public GameObject coinPickupPrefab;
    public int coinsDropped = 5;

    void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log($"{gameObject.name} a primit {amount:F1} damage! Viață rămasă: {currentHealth:F1}");

        if (sr != null) StartCoroutine(FlashHit());

        if (currentHealth <= 0f)
        {
            DropCoins();
            Destroy(gameObject);
        }
    }

    void DropCoins()
    {
        if (coinPickupPrefab == null) return;

        for (int i = 0; i < coinsDropped; i++)
        {
            Vector2 offset = new Vector2(Random.Range(-0.6f, 0.6f), Random.Range(0f, 0.5f));
            Instantiate(coinPickupPrefab, (Vector2)transform.position + offset, Quaternion.identity);
        }
    }

    System.Collections.IEnumerator FlashHit()
    {
        Color original = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        if (sr != null) sr.color = original;
    }
}