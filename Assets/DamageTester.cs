using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class DamageTester : MonoBehaviour
{
    private SimpleHealth target;

    void Start()
    {
        target = FindFirstObjectByType<SimpleHealth>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            target.TakeDamage(10);
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            Debug.Log(target.Health);
        }
    }
}