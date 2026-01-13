using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainUI : MonoBehaviour
{
    private PlayerCharacter playerCharacter;
    public Image Health;
    public TMP_Text LevelText;
    public TMP_Text ExperienceText;
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        playerCharacter = player.GetComponent<PlayerCharacter>();
    }

    void UpdateHealth()
    {
        Health.fillAmount = playerCharacter.health / Mathf.Max(.02f , playerCharacter.maxHealth);
    }
    void Update()
    {
        UpdateHealth();   
        LevelText.text = "Lv: " + playerCharacter.level;
        ExperienceText.text = $"XP: {playerCharacter.exp} / {playerCharacter.maxExp}";
    }
}

