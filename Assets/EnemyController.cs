using UnityEngine;
using System.Collections.Generic;

public class EnemyController : MonoBehaviour
{
    public List<EnemyData> enemies = new List<EnemyData>();

    void Start()
    {
        // Creating objects using constructor
        EnemyData goblin = new EnemyData("Goblin", 100, 3.5f);
        EnemyData orc = new EnemyData("Orc", 150, 2.0f);

        enemies.Add(goblin);
        enemies.Add(orc);
        
        //
        EnemyData skeleton = new EnemyData("Skeleton", 80, 4f);
        enemies.Add(skeleton);

        foreach (EnemyData enemy in enemies)
        {
            Debug.Log("Enemy: " + enemy.enemyName + " HP: " + enemy.health);
        }

        // Testing method
        goblin.TakeDamage(25);
    }
}
