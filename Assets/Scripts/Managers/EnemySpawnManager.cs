using UnityEngine;
using System.Collections.Generic;

public class Room
{
    public bool enemyStatus;
    public EnemySpawner[] spawners;
    public BossSpawner[] bossSpawners; 
    public int index;
    public Transform orbSpawn;
}

public class EnemySpawnManager : MonoBehaviour
{
    
    private int[] enemyStatus;
    [SerializeField] private GameObject orb;

    private GameObject[] roomPrefabs;
    private Room[] rooms;
    private List<int> selectedRooms = new List<int>();
    RoomManager rm;

    void Awake()
    {
        rm = (GameObject.Find("RoomManager")).GetComponent<RoomManager>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int current = rm.GetRoomNum();
        if (current < roomPrefabs.Length-1)
        {
            rooms[current].enemyStatus = RoomEnemyStatus(current);
        }
        else
        {
            rooms[current].enemyStatus = RoomBossStatus(current);
        }
        

        //if (rooms[current].enemyStatus == false)
        //{
        //    rm.Gates(roomPrefabs[current]);
        //}
    }

    public void AddRooms()
    {
        for(int i = 0; i < roomPrefabs.Length-1; i++)
        {
            rooms[i] = new Room();
            rooms[i].index = i;
            rooms[i].enemyStatus = true;
            rooms[i].spawners = roomPrefabs[i].GetComponentsInChildren<EnemySpawner>();
            rooms[i].orbSpawn = roomPrefabs[i].transform.Find("OrbSpawn");
        }
        int temp = roomPrefabs.Length - 1;
        rooms[temp] = new Room();
        rooms[temp].index = temp;
        rooms[temp].enemyStatus = true;
        rooms[temp].bossSpawners = roomPrefabs[temp].GetComponentsInChildren<BossSpawner>();
    }

    public void RoomSetup(GameObject[] prefabs)
    {
        roomPrefabs = prefabs;
        rooms = new Room[prefabs.Length];
        Debug.Log("Done Setting Up");
    }

    public bool RoomEnemyStatus(int currentRoom)
    {
        EnemySpawner[] temp = rooms[currentRoom].spawners;
        for (int j = 0; j < temp.Length; j++)
        {
            if (temp[j].GetStatus() == true)
            {
                //Debug.Log("Enemy " + temp[j].name + " is still alive");
                return true;
            }
        }

        if (rooms[currentRoom].enemyStatus == true && rooms[currentRoom].orbSpawn != null)
        {
            Transform pos = rooms[currentRoom].orbSpawn.transform;
            Instantiate(orb, pos.position, pos.rotation);
        }
        return false;
    }

    public bool RoomBossStatus(int currentRoom)
    {
        BossSpawner temp = rooms[currentRoom].bossSpawners[0];
        if(temp.GetStatus() == true)
        {
            return true;
        }

        Debug.Log("YOUVE FINISHED THE GAME");
        return false;
    }

    public void Spawn(int currentRoom)
    {
        Room r = rooms[currentRoom];
        if (currentRoom == roomPrefabs.Length - 1)
        {
            if (r.enemyStatus == true)
            {
                r.bossSpawners[0].SpawnEnemy();
                //for (int k = 0; k < r.bossSpawners.Length; k++)
                //{
                //    r.bossSpawners[k].SpawnEnemy();
                //}
            }
        }
        else
        {
            if (r.enemyStatus == true)
            {
                for (int k = 0; k < r.spawners.Length; k++)
                {
                    r.spawners[k].SpawnEnemy();
                }
            }
        }
        
    }
}
