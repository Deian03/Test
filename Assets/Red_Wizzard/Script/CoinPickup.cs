using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    public int coinValue = 1;

    [Header("Efect de Magnet")]
    public float popDelay = 0.35f;        // Cât durează micul „salt” înainte să pornească spre Player
    public float attractSpeed = 12f;      // Viteza de pornire spre Player
    public float acceleration = 28f;      // Cât de repede accelerează spre Player

    private Transform playerTransform;
    private Vector2 popVelocity;
    private float spawnTime;
    private float currentSpeed;
    private bool collected = false;

    void Start()
    {
        spawnTime = Time.time;
        currentSpeed = attractSpeed;

        // Caută automat jucătorul activ în scenă după Tag-ul "Player"
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        // Îi dă o mică direcție aleatorie în sus/lateral la apariție, ca să arate natural
        popVelocity = new Vector2(Random.Range(-2.5f, 2.5f), Random.Range(2f, 4.5f));
    }

    void Update()
    {
        if (collected) return;

        // Faza 1: Mic salt la apariție (0.35 secunde)
        if (Time.time - spawnTime < popDelay)
        {
            transform.Translate(popVelocity * Time.deltaTime);
            // Încetinește treptat saltul
            popVelocity = Vector2.Lerp(popVelocity, Vector2.zero, 6f * Time.deltaTime);
        }
        // Faza 2: Magnet către jucător (orice caracter cu Tag "Player")
        else if (playerTransform != null)
        {
            currentSpeed += acceleration * Time.deltaTime;
            // Țintește puțin mai sus de tălpile jucătorului (la nivelul pieptului)
            Vector2 targetPos = (Vector2)playerTransform.position + Vector2.up * 0.5f;
            transform.position = Vector2.MoveTowards(transform.position, targetPos, currentSpeed * Time.deltaTime);

            // Dacă a ajuns foarte aproape, îl colectează chiar dacă nu s-a declanșat Trigger-ul
            if (Vector2.Distance(transform.position, targetPos) < 0.25f)
            {
                CollectCoin();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!collected && other.CompareTag("Player"))
        {
            CollectCoin();
        }
    }

    void CollectCoin()
    {
        collected = true;

        if (playerTransform != null)
        {
            PlayerWallet wallet = playerTransform.GetComponent<PlayerWallet>();
            if (wallet != null)
            {
                wallet.AddCoins(coinValue);
            }
        }

        Destroy(gameObject);
    }
}