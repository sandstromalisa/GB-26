using UnityEngine;

public class Demo : MonoBehaviour
{
    // Drag-n-drop
    public GameObject dragTarget;

    void Start()
    {
        // ===== FINDING OBJECTS =====
        // Drag-n-Drop
        if (dragTarget != null)
            Debug.Log("Found by Drag-n-Drop: " + dragTarget.name);

        // Find by Name
        GameObject byName = GameObject.Find("Enemy1");
        if (byName != null)
            Debug.Log("Found by Name: " + byName.name);

        // ===== USING OBJECTS =====
        // Method invocation
        SimpleHealth health = byName.GetComponent<SimpleHealth>();
        if (health != null)
        {
            health.TakeDamage(10); // call method
            Debug.Log(byName.name + " health after TakeDamage: " + health.Health);
        }

        // Change variable/property
        if (dragTarget != null)
        {
            Renderer rend = dragTarget.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.color = Color.green; // change property
                Debug.Log(dragTarget.name + " color changed to green!");
            }
        }
    }
}