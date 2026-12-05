using UnityEngine;
using System.Collections;

public class RangedEnemyAttack : MonoBehaviour
{
    [Tooltip("Projectile damage")]
    public int damage;
    [Tooltip("Projectile speed")]
    public float speed;
    [Tooltip("Does projectile follow player")]
    public bool trackPlayer;
    [Tooltip("Delay for projectile to read player movement")]
    public float moveDelay;
    [Tooltip("Health of projectile")]
    public int health;

    private GameObject character;
    private Rigidbody2D rb;
    private float distance;
    private float timer;

    private Despawn despawner; // For despawning

    void Awake()
    {
        //GameObject enemyObject = transform.parent.gameObject;
        GameObject[] temp = GameObject.FindGameObjectsWithTag("Player");
        character = temp[0];
        rb = GetComponent<Rigidbody2D>();
        despawner = GetComponent<Despawn>();
        //enemy = enemyObject.GetComponent<Enemy>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if(health <= 0)
        {
            health = 0;
            despawner.DespawnObject();
        }
    }

    void FixedUpdate()
    {
        distance = Vector3.Distance(character.transform.position, transform.position);
        if (timer > 0f)
        {
            timer -= Time.deltaTime;
        }
        else if (trackPlayer == true)
        {
            Vector3 direction = (character.transform.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
            rb.linearVelocity = direction * speed;
            timer = moveDelay;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == character)
        {
            RangedAttackHit(character);
            despawner.DespawnObject();
        }
        else if (collision.gameObject.CompareTag("Walls"))
        {
            despawner.DespawnObject();
        }
    }

    void RangedAttackHit(GameObject cha) // When projectile hits player, give them damage
    {
        Debug.Log("Attack has hit");
        cha.GetComponent<Character>().TakeDamage(damage);
    }

    public void Shoot(Vector3 direction) // Shoots projectile in direction of player
    {
        rb.linearVelocity = direction * speed;
    }

    public void TakeDamage(int damage) // Projectile takes damage
    {
        Debug.Log(damage);
        health -= damage;
    }
}
