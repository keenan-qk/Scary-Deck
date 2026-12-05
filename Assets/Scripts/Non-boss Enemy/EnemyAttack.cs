using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class EnemyAttack : MonoBehaviour
{
    public Vector3 oldPosition;

    [Tooltip("How long enemy hitbox will remain active for upon attack")]
    public float time;
    [Tooltip("Does the attack stun the player")]
    public bool stuns;
    [Tooltip("How long does attack stun player if at all")]
    public float stunTime;

    private GameObject character;
    public int damage;

    [SerializeField] private float timer;
    public float degreeOfRotation;
    private float iniAngle;


    public void Awake()
    {
        GameObject[] temp = GameObject.FindGameObjectsWithTag("Player");
        character = temp[0];
    }

    public void Start()
    {

    }

    public void Update()
    {
        if (timer < time)
        {
            timer += Time.deltaTime;

        }
        else if (timer >= time)
        {
            gameObject.SetActive(false);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject == character)
        {
            AttackHit(character);
        }
    }

    public void AttackHit(GameObject cha)
    {
        Debug.Log("Attack has hit");
        cha.GetComponent<Character>().TakeDamage(damage);
        if (stuns)
        {
            cha.GetComponent<Character>().Stun(stunTime);
        }
        gameObject.SetActive(false);
    }

    public void Attack(int dam)
    {
        Debug.LogWarning("Attack Load");
        damage = dam;
        gameObject.SetActive(true);
        //Collider2D c = GetComponent<Collider2D>();
        //c.isTrigger = true;
        timer = 0;
    }
}