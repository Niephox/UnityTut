using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCharacter : MonoBehaviour
{
    public CharacterController characterController;
    public int health;
    public int maxHealth;
    public int maxExp;
    public int level;
    public int exp;
    public GameObject HitVFX;
    public GameObject GameOverUIPrefab;
    
    public PlayerStats playerStats;
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        maxHealth = playerStats.maxHealth;
        health = maxHealth;
        level = 1;
        maxExp = 100;
    }

    public void AddXP(int amount)
    {
        exp += amount;
        if (exp >= maxExp)
        {
            level++;
            exp = 0;
            maxExp = 100 + 50 * level;
        }
    }
    void Update()
    {
        Move();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        Instantiate(HitVFX, transform.position, Quaternion.identity);
        if (health <= 0)
        {
            Time.timeScale = 0;
            Instantiate(GameOverUIPrefab, transform.position, Quaternion.identity);
            Debug.Log("GAME OVER");
        }
    }
    void Move()
    {
        if (characterController == null) return;
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        if (x != 0 || z != 0)
        {
            Vector3 move = new Vector3(x, 0f, z);
            move = move.normalized; // no more extra speeds
            characterController.Move(move * playerStats.moveSpeed * Time.deltaTime);
        }
    }
}