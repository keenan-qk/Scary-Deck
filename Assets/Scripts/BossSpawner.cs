using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    public GameObject bossPrefab;

    [SerializeField] private bool enemyStatus;
    [SerializeField] private GameObject savedEnemy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public bool GetStatus()
    {
        return enemyStatus;
    }

    public void SpawnEnemy()
    {
        savedEnemy = Instantiate(bossPrefab, transform.position, transform.rotation);
        enemyStatus = true;

        BossEnemy bossScript = savedEnemy.GetComponent<BossEnemy>();
        bossScript.Initialize(this);
        if (savedEnemy == null)
        {
            Debug.LogWarning("Error in instantiating enemy from spawner");
        }
    }

    public void EnemyDead()
    {
        enemyStatus = false;
        savedEnemy = null;
        Debug.Log("Enemy died");
        return;
    }
}

