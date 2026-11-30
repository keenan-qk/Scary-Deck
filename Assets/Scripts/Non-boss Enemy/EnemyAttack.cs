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
    //public bool rotates = false;

    private GameObject character;
    public int damage;
    private float timer;
    public float degreeOfRotation;
    private float iniAngle;

    public void Awake()
    {
        GameObject[] temp = GameObject.FindGameObjectsWithTag("Player");
        character = temp[0];
    }

    public void Start()
    {
        //oldPosition = gameObject.transform.position;
        //iniAngle = gameObject.transform.eulerAngles.z + (45 - (degreeOfRotation / 2) + 45);
        //gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 0, iniAngle));
        //gameObject.SetActive(false);
    }

    public void Update()
    {
        timer += Time.deltaTime;
        if (degreeOfRotation != 0)
        {
            gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 0, iniAngle +
                (timer * (degreeOfRotation / time))));
        }

        if (timer > time)
        {
            gameObject.SetActive(false);
        }
    }

    public void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject == character)
        {
            AttackHit(character);
            gameObject.SetActive(false);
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
    }

    public void Attack(int dam)
    {
        damage = dam;
        gameObject.SetActive(true);
        timer = time;
    }
}