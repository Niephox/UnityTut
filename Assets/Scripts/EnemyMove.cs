using System;
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    public Transform target;
    public float speed = 3f;
    public CharacterController controller;
    public float cooldown;
    public bool attack;
    PlayerCharacter player;
    public int health = 20;
    public int maxHealth = 20;
    public GameObject OrbPrefab;
    void Start()
    {
        health = maxHealth;
        target = GameObject.FindGameObjectWithTag("Player").transform;
        player = target.gameObject.GetComponent<PlayerCharacter>();
        controller = GetComponent<CharacterController>();
    }

    public void GetDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Instantiate(OrbPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            attack = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            attack = false;
        }
    }

    private void Hit()
    {
        if (player == null) return;
        player.TakeDamage(10);
        lastAttack = Time.time;
    }

    public float lastAttack;

    void Update()
    {
        Move();
        if (attack)
        {
            if (Time.time > lastAttack + cooldown)
            {
                Hit();
            }
        }
    }

    public void Move()
    {
        if (controller == null) return;
        if (target == null) return;

        Vector3 dir = target.position - transform.position;
        dir.y = 0f;

        if (dir.magnitude > 0.1f)
        {
            controller.Move(dir.normalized * speed * Time.deltaTime);
        }
    }
}