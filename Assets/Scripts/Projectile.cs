using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 2f;
    public PlayerStats playerStats;
    private PlayerCharacter playerCharacter;
    float timer;

    private void Start()
    {
         playerCharacter = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCharacter>();
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        //transform.position += transform.forward * (Mathf.Lerp(speed,speed*3,playerCharacter.level/10f)) * Time.deltaTime;
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyMove enemy = other.GetComponent<EnemyMove>();
            if (enemy)
            {
                int damage = playerStats.damage;
                int damageScaled = Mathf.FloorToInt(damage * playerCharacter.level * 0.35f);
                int finalDamage = damage + damageScaled;
                enemy.GetDamage(finalDamage);
            }
            Destroy(gameObject);
        }
    }
}