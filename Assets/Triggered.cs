using UnityEngine;

public class Triggered : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log(gameObject.name + " was triggered by " + other.gameObject.name);
    }
}
