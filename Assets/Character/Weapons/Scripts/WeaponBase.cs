using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Analytics;
using UnityEngine;

public abstract class WeaponBase : MonoBehaviour //foundational base of ALL weapons
{
    public WeaponData weaponData;
    private HashSet<GameObject> triggeredObjects;

    float timer;
    float iniAngle; //the initial angle of the gameObject
    private bool goAgain;
    private Vector2 initVel;

    private void Awake()
    {
        goAgain = true;
        triggeredObjects = new HashSet<GameObject>();
    }

    private void Start()
    {
        if(weaponData.weaponStats.attackBehavior.isItem)
        {
            gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        }

        timer = 0;
        if (weaponData.weaponStats.attackBehavior.isRotate) //change to is less than 90 degrees
        {
            iniAngle = gameObject.transform.eulerAngles.z + (45 - (weaponData.weaponStats.attackBehavior.degreeOfRotation / 2) + 45); //offsets the angle a bit
            gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 0, iniAngle));
        }
    }

    public void Update()
    {
        timer += Time.deltaTime;
        if (weaponData.weaponStats.attackBehavior.degreeOfRotation != 0) //if object should not be rotated then it will not be rotated
        {
            gameObject.transform.rotation = Quaternion.Euler(new Vector3(0, 0, iniAngle +
                (timer * (weaponData.weaponStats.attackBehavior.degreeOfRotation / weaponData.weaponStats.attackBehavior.timeToDestroy))));
            //changes the rotation based on how long it takes for the attack to finish and the degrees of the attack
        }

        if(weaponData.weaponStats.projectileSpeed == 0 && weaponData.weaponStats.attackBehavior.degreeOfRotation > -1)
        {
            gameObject.transform.position = GameObject.FindWithTag("Player").transform.position;
        }

        if (timer > weaponData.weaponStats.attackBehavior.timeToDestroy && goAgain)
        {
            if(weaponData.weaponStats.attackBehavior.isSpawnObject)
            {
                Attack();
                goAgain = false;
            }
            else
            {
                OnDeath();
                Destroy(gameObject);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D trigger)
    {
        if (weaponData.weaponStats.attackBehavior.isItem)
        {
            Character c = trigger.gameObject.GetComponent<Character>();

            if (c != null)
            {
                c.TakeDamage(-(weaponData.weaponStats.damage));
                StartCoroutine(Wait());
            }
        }

        if (weaponData.weaponStats.attackBehavior.isOneTimeDestroy)
        {
            Enemy e = trigger.gameObject.GetComponent<Enemy>();
            BossEnemy b = trigger.gameObject.GetComponent<BossEnemy>();
            RangedEnemyAttack p = trigger.gameObject.GetComponent<RangedEnemyAttack>();

            if (e != null)
            {
                if (weaponData.weaponStats.damage > 0)
                {
                    PostDamage(weaponData.weaponStats.damage, e.transform.position);
                    e.TakeDamage(weaponData.weaponStats.damage);
                }
                Destroy(gameObject);
            }
            if(b != null)
            {
                if (weaponData.weaponStats.damage > 0)
                {
                    PostDamage(weaponData.weaponStats.damage, b.transform.position);
                    b.TakeDamage(weaponData.weaponStats.damage);
                }
                Destroy(gameObject);
            }
            if(p != null)
            {
                if(weaponData.weaponStats.damage > 0)
                {
                    PostDamage(weaponData.weaponStats.damage, p.transform.position);
                    p.TakeDamage(weaponData.weaponStats.damage);
                }
            }
            
        }
        else if (!triggeredObjects.Contains(trigger.gameObject))
        {
            triggeredObjects.Add(trigger.gameObject);

            Enemy e = trigger.gameObject.GetComponent<Enemy>();
            BossEnemy b = trigger.gameObject.GetComponent<BossEnemy>();
            RangedEnemyAttack p = trigger.gameObject.GetComponent<RangedEnemyAttack>();

            if (e != null)
            {
                if(weaponData.weaponStats.damage > 0)
                {
                    PostDamage(weaponData.weaponStats.damage, e.transform.position);
                    e.TakeDamage(weaponData.weaponStats.damage);
                }
            }
            if (b != null)
            {
                if(weaponData.weaponStats.damage > 0)
                {
                    PostDamage(weaponData.weaponStats.damage, b.transform.position);
                    b.TakeDamage(weaponData.weaponStats.damage);
                }
            }
            if (p != null)
            {
                if (weaponData.weaponStats.damage > 0)
                {
                    PostDamage(weaponData.weaponStats.damage, p.transform.position);
                    p.TakeDamage(weaponData.weaponStats.damage);
                }
            }
        }
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(weaponData.weaponStats.attackBehavior.timeToDestroy);

        Destroy(gameObject);

        yield return null;
    }

    public abstract void Attack(); //child classes will attack with this

    public abstract void OnDeath();

    public void SetData(WeaponData wd) //sets data of weapon to correct values
    {
        weaponData = wd;
    }

    public void Stall(float stall)
    {
        gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 0);

        StartCoroutine(Wait2(weaponData.weaponStats.attackBehavior.timeToDestroy*stall));
    }

    private IEnumerator Wait2(float stall)
    {
        yield return new WaitForSeconds(stall);

        gameObject.GetComponent<Rigidbody2D>().linearVelocity = initVel;

        yield return null;
    }

    public void StartFist()
    {
        Character c = GameObject.FindWithTag("Player").GetComponent<Character>();

        c.FistOn();
    }

    public void Fist()
    {
        Vector3 loc = gameObject.transform.position;

        Character c = GameObject.FindWithTag("Player").GetComponent<Character>();

        c.Fist(loc, weaponData.weaponStats.projectileSpeed, weaponData.weaponStats.attackBehavior.timeToDestroy);


        StartCoroutine(Wait3());
    }

    private IEnumerator Wait3()
    {
        yield return new WaitForSeconds(weaponData.weaponStats.attackBehavior.timeToDestroy);

        Destroy(gameObject);

        yield return null;
    }

    public void SetInitVel(Vector2 linearVelocity)
    {
        initVel = linearVelocity;
    }

    public virtual void PostDamage(int damage, Vector3 targetPosition)
    {
        //MessageSystem.instance.PostMessage(damage.ToString(), targetPosition);
    }
}

