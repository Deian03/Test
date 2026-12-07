using UnityEngine;

public class CoinProjectile : MonoBehaviour
{
    public float speed = 14f;
    public float lifeTime = 2f;
    private float direction = 1f;
    private float damage;

    public void Setup(float dir, float dmg)
    {
        direction = dir;
        damage = dmg;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyHealth enemy = other.GetComponent<EnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}