using UnityEngine;

[System.Serializable] // Makes it visible in Inspector
public class EnemyData
{
    public string enemyName;
    public int health;
    public float speed;

    public EnemyData(string name, int hp, float spd)
    {
        enemyName = name;
        health = hp;
        speed = spd;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log(enemyName + " took " + damage + " damage. HP left: " + health);
    }
}