using UnityEngine;

public class MoneyBillProjectile : MonoBehaviour
{
    public float fallSpeed = 3.5f;
    public float swaySpeed = 5f;
    public float swayAmount = 1.2f;
    public float lifeTime = 2.5f;
    [HideInInspector] public float damage;

    private float timeOffset;

    void Start()
    {
        timeOffset = Random.Range(0f, 10f);
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        float swayX = Mathf.Sin((Time.time + timeOffset) * swaySpeed) * swayAmount;
        transform.Translate(new Vector2(swayX, -fallSpeed) * Time.deltaTime);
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