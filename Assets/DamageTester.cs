using UnityEngine;

public class DamageTester : MonoBehaviour
{
    private SimpleHealth target;

    void Start()
    {
        target = FindObjectOfType<SimpleHealth>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            target.TakeDamage(10);
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            Debug.Log("Target HP is: " + target.Health);
        }
    }
}