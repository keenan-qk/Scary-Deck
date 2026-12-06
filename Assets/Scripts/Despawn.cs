using UnityEngine;

public class Despawn : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DespawnObject()
    {
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
