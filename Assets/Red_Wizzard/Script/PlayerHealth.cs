using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;
    private SpriteRenderer sr;

    void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"Player lovit! Damage: {damage} | Viață rămasă: {currentHealth}");

        if (sr != null) StartCoroutine(FlashRed());

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    System.Collections.IEnumerator FlashRed()
    {
        Color orig = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.12f);
        if (sr != null) sr.color = orig;
    }

    void Die()
    {
        Debug.Log("Player a murit!");
        // Aici poți reîncărca scena sau afișa un ecran de Game Over
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}