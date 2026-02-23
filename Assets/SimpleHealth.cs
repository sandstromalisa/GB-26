using UnityEngine;

public class SimpleHealth : MonoBehaviour
{
    public int health = 100;

    public int Health => health; // Getter (encapsulation)

    public void TakeDamage(int amount)
    {
        health -= amount;
        Debug.Log(gameObject.name + " HP: " + health);

        if (health <= 0)
        {
            Debug.Log(gameObject.name + " destroyed!");
        }
    }
}