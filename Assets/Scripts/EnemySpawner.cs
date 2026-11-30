using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] spawnableEnemies;
    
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
        int randNum = Random.Range(0, spawnableEnemies.Length);
        savedEnemy = Instantiate(spawnableEnemies[randNum], transform.position, transform.rotation);
        enemyStatus = true;

        Enemy enemyScript = savedEnemy.GetComponent<Enemy>();
        enemyScript.Initialize(this);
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
