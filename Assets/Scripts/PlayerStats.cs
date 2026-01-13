using UnityEngine;

[CreateAssetMenu(menuName = "Game/Player Stats")]
public class PlayerStats : ScriptableObject
{
    public int maxHealth;
    public float moveSpeed;
    public int damage;
}
